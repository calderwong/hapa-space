using HapaBlackHorizon.Interaction;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HapaBlackHorizon.EditorVerification
{
    [InitializeOnLoad]
    public static class HapaBlackHorizonDemoLauncher
    {
        public const string ScenePath = "Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity";
        private const string GuardSessionKey = "HapaBlackHorizonDemoLauncher.BlankSceneGuardChecked";

        static HapaBlackHorizonDemoLauncher()
        {
            EditorApplication.delayCall += RecoverFromDefaultBlankScene;
        }

        [MenuItem("Hapa/Black Horizon/Open MVP Demo")]
        public static void OpenScene()
        {
            OpenSceneIfAvailable(promptToSave: true);
        }

        [MenuItem("Hapa/Black Horizon/Launch MVP Demo")]
        public static void Launch()
        {
            if (!OpenSceneIfAvailable(promptToSave: true))
            {
                return;
            }

            EditorApplication.delayCall += EnterPlayMode;
        }

        [MenuItem("Hapa/Black Horizon/Verify MVP Demo Launch Guard")]
        public static void VerifyLaunchGuard()
        {
            if (!ValidateSceneAsset(showDialog: true))
            {
                return;
            }

            EnsureSceneInBuildSettings();
            Debug.Log($"[Hapa Black Horizon] Launch guard verified for {ScenePath}.");
        }

        public static void OpenSceneAndPlay()
        {
            Launch();
        }

        public static bool ValidateSceneAsset(bool showDialog)
        {
            var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (sceneAsset != null)
            {
                return true;
            }

            const string message = "Hapa Black Horizon MVP scene is missing. Expected: "
                + ScenePath
                + ". Reimport or restore the HapaBlackHorizon scene folder before launching.";

            Debug.LogError($"[Hapa Black Horizon] {message}");
            if (showDialog)
            {
                EditorUtility.DisplayDialog("Hapa Black Horizon Launch Guard", message, "OK");
            }

            return false;
        }

        public static bool EnsureSceneInBuildSettings()
        {
            if (!ValidateSceneAsset(showDialog: false))
            {
                return false;
            }

            var scenes = EditorBuildSettings.scenes.ToList();
            var existingIndex = scenes.FindIndex(scene => scene.path == ScenePath);
            var changed = false;

            EditorBuildSettingsScene entry;
            if (existingIndex >= 0)
            {
                entry = scenes[existingIndex].enabled
                    ? scenes[existingIndex]
                    : new EditorBuildSettingsScene(ScenePath, true);

                if (!scenes[existingIndex].enabled)
                {
                    changed = true;
                }

                if (existingIndex != 0)
                {
                    scenes.RemoveAt(existingIndex);
                    changed = true;
                }
                else
                {
                    scenes[0] = entry;
                }
            }
            else
            {
                entry = new EditorBuildSettingsScene(ScenePath, true);
                changed = true;
            }

            if (existingIndex != 0)
            {
                scenes.Insert(0, entry);
            }

            if (!changed)
            {
                return true;
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log($"[Hapa Black Horizon] Pinned MVP scene in build settings: {ScenePath}.");
            return true;
        }

        private static bool OpenSceneIfAvailable(bool promptToSave)
        {
            if (!ValidateSceneAsset(showDialog: true))
            {
                return false;
            }

            EnsureSceneInBuildSettings();

            if (promptToSave && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return false;
            }

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            return true;
        }

        private static void RecoverFromDefaultBlankScene()
        {
            EditorApplication.delayCall -= RecoverFromDefaultBlankScene;
            if (SessionState.GetBool(GuardSessionKey, false))
            {
                return;
            }

            SessionState.SetBool(GuardSessionKey, true);
            var activeScene = SceneManager.GetActiveScene();
            if (!LooksLikeDefaultUntitledScene(activeScene) || !ValidateSceneAsset(showDialog: false))
            {
                return;
            }

            EnsureSceneInBuildSettings();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log($"[Hapa Black Horizon] Default blank scene detected; opened {ScenePath}.");
        }

        private static bool LooksLikeDefaultUntitledScene(Scene scene)
        {
            if (!scene.IsValid() || scene.isDirty || scene.path.Length > 0)
            {
                return false;
            }

            var rootNames = new HashSet<string>(scene.GetRootGameObjects().Select(item => item.name));
            return rootNames.Count <= 2
                && rootNames.Contains("Main Camera")
                && rootNames.Contains("Directional Light");
        }

        private static void EnterPlayMode()
        {
            EditorApplication.delayCall -= EnterPlayMode;
            EditorApplication.isPlaying = true;
            EditorApplication.delayCall += PrimeDemoSelection;
        }

        private static void PrimeDemoSelection()
        {
            EditorApplication.delayCall -= PrimeDemoSelection;
            var router = Object.FindAnyObjectByType<HapaInputRouter>();
            router?.RefreshShipsFromScene();
        }
    }
}
