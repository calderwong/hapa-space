using System;
using System.Collections.Generic;
using HapaBlackHorizon.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HapaBlackHorizon.EditorVerification
{
    public static class HapaShipKitRuntimeBinder
    {
        [MenuItem("Hapa/Black Horizon/Bind Runtime Ship Kit Assets")]
        public static void BindRuntimeShipKitAssetsMenu()
        {
            if (!BindScene(HapaBlackHorizonDemoLauncher.ScenePath, saveScene: true, out var message))
            {
                throw new InvalidOperationException(message);
            }

            Debug.Log(message);
        }

        public static bool BindScene(string scenePath, bool saveScene, out string message)
        {
            if (string.IsNullOrWhiteSpace(scenePath))
            {
                message = "[Hapa Black Horizon] Cannot bind runtime ship kit assets: scene path is empty.";
                return false;
            }

            var activeScene = SceneManager.GetActiveScene();
            if (!string.Equals(activeScene.path, scenePath, StringComparison.Ordinal))
            {
                activeScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            }

            var bootstrap = UnityEngine.Object.FindAnyObjectByType<FleetBootstrap>(FindObjectsInactive.Include);
            if (bootstrap == null)
            {
                message = $"[Hapa Black Horizon] Cannot bind runtime ship kit assets: no FleetBootstrap in {scenePath}.";
                return false;
            }

            var library = bootstrap.GetComponent<HapaShipKitRuntimeLibrary>();
            if (library == null)
            {
                library = bootstrap.gameObject.AddComponent<HapaShipKitRuntimeLibrary>();
            }

            var entries = new List<HapaShipKitRuntimeLibrary.PrefabEntry>();
            var materialEntries = new List<HapaShipKitRuntimeLibrary.MaterialEntry>();
            var missing = new List<string>();
            var paths = HapaShipKitRuntimeLibrary.RequiredPrefabPaths;
            for (var i = 0; i < paths.Length; i++)
            {
                var path = paths[i];
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                {
                    missing.Add(path);
                    continue;
                }

                entries.Add(new HapaShipKitRuntimeLibrary.PrefabEntry
                {
                    assetPath = path,
                    prefab = prefab
                });
            }

            var materialPaths = HapaShipKitRuntimeLibrary.RequiredMaterialPaths;
            for (var i = 0; i < materialPaths.Length; i++)
            {
                var path = materialPaths[i];
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null)
                {
                    missing.Add(path);
                    continue;
                }

                materialEntries.Add(new HapaShipKitRuntimeLibrary.MaterialEntry
                {
                    assetPath = path,
                    material = material
                });
            }

            library.SetPrefabEntriesForEditor(entries.ToArray());
            library.SetMaterialEntriesForEditor(materialEntries.ToArray());
            EditorUtility.SetDirty(library);
            EditorSceneManager.MarkSceneDirty(activeScene);

            if (saveScene)
            {
                EditorSceneManager.SaveScene(activeScene);
                AssetDatabase.SaveAssets();
            }

            message = missing.Count == 0
                ? $"[Hapa Black Horizon] Bound {entries.Count} runtime ship kit prefabs and {materialEntries.Count} kit materials into {scenePath}."
                : $"[Hapa Black Horizon] Bound {entries.Count} runtime ship kit prefabs and {materialEntries.Count} kit materials into {scenePath}; missing {missing.Count}: {string.Join(", ", missing)}";

            return missing.Count == 0;
        }
    }
}
