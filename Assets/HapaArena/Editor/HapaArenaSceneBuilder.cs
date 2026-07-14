using System;
using System.IO;
using Hapa.Arena.Content;
using Hapa.Arena.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hapa.Arena.Editor
{
    public static class HapaArenaSceneBuilder
    {
        public const string ScenePath = "Assets/HapaArena/Scenes/StemFleetArena.unity";
        public const string CatalogPath = "Assets/HapaArena/Content/FoundationArenaPresentationCatalog.asset";

        [MenuItem("Hapa/Arena/Create or Refresh Foundation Scene")]
        public static void CreateOrRefreshFoundationScene()
        {
            EnsureDirectory("Assets/HapaArena/Scenes");
            EnsureDirectory("Assets/HapaArena/Content");
            var catalog = AssetDatabase.LoadAssetAtPath<ArenaPresentationCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ArenaPresentationCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "StemFleetArena";
            var composition = new GameObject("HapaArena_CompositionRoot");
            var surface = new GameObject("SurfaceRoot").transform;
            var airspace = new GameObject("AirspaceRoot").transform;
            var hud = new GameObject("HudRoot").transform;
            surface.SetParent(composition.transform, false);
            airspace.SetParent(composition.transform, false);
            hud.SetParent(composition.transform, false);

            var cameraObject = new GameObject("ArenaCamera");
            cameraObject.transform.SetParent(composition.transform, false);
            cameraObject.transform.position = new Vector3(0f, 14f, -14f);
            cameraObject.transform.rotation = Quaternion.Euler(35f, 0f, 0f);
            var arenaCamera = cameraObject.AddComponent<Camera>();
            arenaCamera.tag = "MainCamera";
            var bootstrap = composition.AddComponent<ArenaBootstrap>();
            bootstrap.Configure(surface, airspace, hud, arenaCamera, catalog);

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Failed to save the isolated StemFleetArena scene.");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Hapa Arena] Scene contract created at {ScenePath}.");
        }

        private static void EnsureDirectory(string assetPath)
        {
            var absolute = Path.Combine(Directory.GetParent(Application.dataPath)?.FullName ?? string.Empty, assetPath);
            if (!Directory.Exists(absolute)) Directory.CreateDirectory(absolute);
        }
    }
}
