using System;
using System.IO;
using Hapa.Arena.Presentation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaPerformanceBenchmarkBuilder
    {
        public const string ScenePath = "Assets/HapaArena/Scenes/ArenaPerformanceBenchmark.unity";
        public const string BudgetPath = "Assets/HapaArena/Resources/ArenaPerformanceBudgets.json";
        public const string PlayerPath = "Builds/HapaArenaPerformance/HapaArenaPerformance.app";

        public static void Build()
        {
            var avatar = AssetDatabase.LoadAssetAtPath<GameObject>(HapaArenaAvatarPilotBuilder.PrefabPath);
            var budgets = AssetDatabase.LoadAssetAtPath<TextAsset>(BudgetPath);
            if (avatar == null || budgets == null) throw new InvalidOperationException("Performance benchmark inputs are missing.");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "ArenaPerformanceBenchmark";
            var root = new GameObject("ArenaPerformanceBenchmarkRoot");
            var audio = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/HapaArena/Generated/FoundationAudio" })
                .Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<AudioClip>).Where(item => item != null).Take(8).ToArray();
            root.AddComponent<ArenaPerformanceBenchmarkRunner>().Configure(avatar, budgets, audio);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            var lightObject = new GameObject("Key Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 2.2f;
            lightObject.transform.rotation = Quaternion.Euler(42f, -32f, 0f);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("Could not save benchmark scene.");

            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? string.Empty;
            var playerAbsolute = Path.Combine(projectRoot, PlayerPath);
            Directory.CreateDirectory(Path.GetDirectoryName(playerAbsolute) ?? projectRoot);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = playerAbsolute,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Performance player build failed: {report.summary.result} ({report.summary.totalErrors} errors).");
            Debug.Log($"[Hapa Arena Performance] Built {playerAbsolute} ({report.summary.totalSize} bytes). ");
        }
    }
}
