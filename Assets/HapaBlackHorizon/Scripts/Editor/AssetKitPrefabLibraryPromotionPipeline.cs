using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace HapaBlackHorizon.EditorGenerated
{
    public static class AssetKitPrefabLibraryPromotionPipeline
    {
        private const string InputPath = "Assets/HapaBlackHorizon/Data/Generated/phase4b_asset_kit_prefab_library_modules.json";
        private const string ReportPath = "/tmp/phase4b_asset_kit_prefab_library_promotion_unity_report.json";

        [MenuItem("Hapa/Black Horizon/Promote Asset Kit Prefab Library")]
        public static void PromoteKitLibrary()
        {
            var input = LoadInput();
            var prefabWrites = 0;
            var missingSources = new StringBuilder();
            var failedTargets = new StringBuilder();
            string error = null;

            try
            {
                if (input == null || input.modules == null || input.modules.Length == 0)
                {
                    WriteReport(false, 0, 0, "missing_input", string.Empty, string.Empty);
                    EditorApplication.Exit(1);
                    return;
                }

                foreach (var module in input.modules)
                {
                    if (module == null || string.IsNullOrWhiteSpace(module.id))
                    {
                        AppendToken(failedTargets, "missing_module_id");
                        continue;
                    }

                    var source = AssetDatabase.LoadAssetAtPath<GameObject>(module.sourcePrefabPath);
                    if (source == null)
                    {
                        AppendToken(missingSources, module.sourcePrefabPath);
                        continue;
                    }

                    EnsureAssetFolder(Path.GetDirectoryName(module.targetPrefabPath).Replace("\\", "/"));
                    var root = BuildWrapperRoot(module, source);
                    var prefab = PrefabUtility.SaveAsPrefabAsset(root, module.targetPrefabPath, out var success);
                    UnityEngine.Object.DestroyImmediate(root);

                    if (!success || prefab == null)
                    {
                        AppendToken(failedTargets, module.targetPrefabPath);
                        continue;
                    }

                    AssetDatabase.ImportAsset(module.targetPrefabPath, ImportAssetOptions.ForceUpdate);
                    prefabWrites++;
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            catch (Exception exc)
            {
                error = exc.ToString();
                Debug.LogException(exc);
            }

            var successReport = error == null
                && input != null
                && input.modules != null
                && prefabWrites == input.modules.Length
                && missingSources.Length == 0
                && failedTargets.Length == 0;
            WriteReport(
                successReport,
                input == null || input.modules == null ? 0 : input.modules.Length,
                prefabWrites,
                error ?? string.Empty,
                missingSources.ToString(),
                failedTargets.ToString()
            );

            if (!successReport)
            {
                EditorApplication.Exit(1);
            }
        }

        private static ModuleInputEnvelope LoadInput()
        {
            var absoluteInputPath = Path.Combine(Directory.GetCurrentDirectory(), InputPath);
            if (!File.Exists(absoluteInputPath))
            {
                return null;
            }

            return JsonUtility.FromJson<ModuleInputEnvelope>(File.ReadAllText(absoluteInputPath));
        }

        private static GameObject BuildWrapperRoot(ModuleInput module, GameObject source)
        {
            var safeId = SafeName(module.id);
            var root = new GameObject("BH_KitModule_" + safeId);
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, Math.Max(0.25f, module.footprintY * 0.5f), 0f);
            collider.size = new Vector3(
                Math.Max(0.75f, module.footprintX),
                Math.Max(0.75f, module.footprintY),
                Math.Max(0.75f, module.footprintZ)
            );

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
            instance.name = "SourcePrefab_" + safeId;
            instance.transform.SetParent(root.transform, false);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            var scale = module.scaleDefault <= 0f ? 1f : module.scaleDefault;
            instance.transform.localScale = Vector3.one * scale;

            CreateMetadata(root.transform, module, safeId);
            CreateSocketAnchors(root.transform, module, safeId);
            CreateGuideLight(root.transform, module.category);
            return root;
        }

        private static void CreateMetadata(Transform parent, ModuleInput module, string safeId)
        {
            var metadata = new GameObject("BH_ModuleMetadata_" + safeId);
            metadata.transform.SetParent(parent, false);
            metadata.transform.localPosition = new Vector3(0f, Math.Max(0.65f, module.footprintY + 0.2f), 0f);
            metadata.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);

            var text = metadata.AddComponent<TextMesh>();
            text.text = module.label + "\n" + module.id + "\n" + module.category + " | " + module.roles;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 26;
            text.characterSize = 0.032f;
            text.color = CategoryColor(module.category);

            var sourceRef = new GameObject("BH_SourcePrefabRef_" + safeId);
            sourceRef.transform.SetParent(parent, false);

            var category = new GameObject("BH_Category_" + SafeName(module.category));
            category.transform.SetParent(parent, false);

            var roles = new GameObject("BH_Roles_" + SafeName(module.roles));
            roles.transform.SetParent(parent, false);

            var grant = new GameObject("BH_AuthorityGrant_human_authorization_grant_2026_05_31");
            grant.transform.SetParent(parent, false);
        }

        private static void CreateSocketAnchors(Transform parent, ModuleInput module, string safeId)
        {
            var socketRoot = new GameObject("BH_Sockets_" + safeId);
            socketRoot.transform.SetParent(parent, false);

            if (string.IsNullOrWhiteSpace(module.socketIds))
            {
                return;
            }

            var ids = module.socketIds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            for (var index = 0; index < ids.Length; index++)
            {
                var socket = new GameObject("BH_Socket_" + SafeName(ids[index]));
                socket.transform.SetParent(socketRoot.transform, false);
                socket.transform.localPosition = new Vector3((index - (ids.Length - 1) * 0.5f) * 0.36f, 0.18f, 0f);
            }
        }

        private static void CreateGuideLight(Transform parent, string category)
        {
            var lightObject = new GameObject("BH_CategoryGuideLight_" + SafeName(category));
            lightObject.transform.SetParent(parent, false);
            lightObject.transform.localPosition = new Vector3(0f, 1.7f, -1.15f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = CategoryColor(category);
            light.intensity = 0.65f;
            light.range = 4.5f;
            light.shadows = LightShadows.None;
        }

        private static Color CategoryColor(string category)
        {
            switch ((category ?? string.Empty).ToLowerInvariant())
            {
                case "hull": return new Color(0.35f, 0.95f, 1f, 1f);
                case "district": return new Color(0.52f, 0.9f, 0.7f, 1f);
                case "sensor": return new Color(0.75f, 0.55f, 1f, 1f);
                case "panel": return new Color(0.55f, 0.85f, 1f, 1f);
                case "engine": return new Color(1f, 0.62f, 0.25f, 1f);
                case "weapon": return new Color(1f, 0.35f, 0.45f, 1f);
                case "artifact": return new Color(0.95f, 0.85f, 0.35f, 1f);
                case "fx": return new Color(0.95f, 0.35f, 1f, 1f);
                case "interior": return new Color(0.4f, 1f, 0.78f, 1f);
                default: return new Color(0.65f, 0.9f, 1f, 1f);
            }
        }

        private static void EnsureAssetFolder(string assetFolder)
        {
            if (AssetDatabase.IsValidFolder(assetFolder))
            {
                return;
            }

            var parts = assetFolder.Split('/');
            var current = parts[0];
            for (var index = 1; index < parts.Length; index++)
            {
                var next = current + "/" + parts[index];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[index]);
                }
                current = next;
            }
        }

        private static void AppendToken(StringBuilder builder, string value)
        {
            if (builder.Length > 0)
            {
                builder.Append("|");
            }
            builder.Append(value ?? string.Empty);
        }

        private static string SafeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "unknown";
            }

            var builder = new StringBuilder(value.Length);
            foreach (var ch in value)
            {
                builder.Append(char.IsLetterOrDigit(ch) ? ch : '_');
            }
            return builder.ToString().Trim('_');
        }

        private static void WriteReport(bool success, int moduleCount, int prefabWrites, string error, string missingSources, string failedTargets)
        {
            var json = "{\n" +
                       "  \"generatedAt\":\"" + DateTime.UtcNow.ToString("O") + "\",\n" +
                       "  \"success\":" + (success ? "true" : "false") + ",\n" +
                       "  \"inputPath\":\"" + JsonEscape(InputPath) + "\",\n" +
                       "  \"targetRoot\":\"Assets/HapaBlackHorizon/Prefabs/KitLibrary\",\n" +
                       "  \"moduleCount\":" + moduleCount + ",\n" +
                       "  \"prefabWrites\":" + prefabWrites + ",\n" +
                       "  \"expectedPrefabWrites\":12,\n" +
                       "  \"missingSources\":\"" + JsonEscape(missingSources) + "\",\n" +
                       "  \"failedTargets\":\"" + JsonEscape(failedTargets) + "\",\n" +
                       "  \"error\":\"" + JsonEscape(error ?? string.Empty) + "\"\n" +
                       "}\n";
            File.WriteAllText(ReportPath, json);
        }

        private static string JsonEscape(string value)
        {
            return (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r");
        }

        [Serializable]
        private sealed class ModuleInputEnvelope
        {
            public ModuleInput[] modules;
        }

        [Serializable]
        private sealed class ModuleInput
        {
            public string id;
            public string label;
            public string category;
            public string roles;
            public string sourcePrefabPath;
            public string targetPrefabPath;
            public string socketIds;
            public int socketCount;
            public float footprintX;
            public float footprintY;
            public float footprintZ;
            public float scaleDefault;
        }
    }
}
