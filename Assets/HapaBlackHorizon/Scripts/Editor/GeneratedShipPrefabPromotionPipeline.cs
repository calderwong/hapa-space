using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace HapaBlackHorizon.EditorGenerated
{
    public static class GeneratedShipPrefabPromotionPipeline
    {
        private const string TargetPrefabPath = "Assets/HapaBlackHorizon/Prefabs/Generated/BH_GeneratedShip_hapa_telemetry_node_AWACS.prefab";
        private const string ReportPath = "/tmp/phase4b_generated_ship_prefab_promotion_unity_report.json";

        private const string HullPath = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Spaceship/P_Oblivion_Drone_01.prefab";
        private const string RadarPath = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Big_Radar_01.prefab";
        private const string AfterburnerPath = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Fx/Particle_Afterburner_Small.prefab";
        private const string ConsolePath = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Console_Group_01.prefab";
        private const string HoloTargetPath = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Target_01.prefab";

        [MenuItem("Hapa/Black Horizon/Promote Generated Telemetry Ship Prefab")]
        public static void PromoteTelemetryPicket()
        {
            var root = new GameObject("BH_GeneratedShip_hapa_telemetry_node_AWACS");
            root.tag = "Untagged";
            var moduleCount = 0;
            var missing = new StringBuilder();

            try
            {
                moduleCount += InstantiateModule(HullPath, root.transform, "Hull_ship.scout.oblivion-drone", Vector3.zero, Vector3.zero, Vector3.one);
                moduleCount += InstantiateModule(RadarPath, root.transform, "DorsalSensor_sensor.radar.big", new Vector3(0f, 2.9f, 0.45f), new Vector3(0f, 0f, 0f), Vector3.one * 0.72f);
                moduleCount += InstantiateModule(AfterburnerPath, root.transform, "AftEngine_engine.afterburner.small", new Vector3(0f, 0.1f, -2.8f), new Vector3(0f, 180f, 0f), Vector3.one * 0.85f);
                moduleCount += InstantiateModule(ConsolePath, root.transform, "InteriorPanel_panel.console.group", new Vector3(0f, -0.2f, 1.25f), new Vector3(0f, 180f, 0f), Vector3.one * 0.8f);
                moduleCount += InstantiateModule(HoloTargetPath, root.transform, "SignalFX_fx.holo.target", new Vector3(0f, 4.35f, 0.2f), Vector3.zero, Vector3.one * 0.65f);

                AppendMissing(missing, HullPath);
                AppendMissing(missing, RadarPath);
                AppendMissing(missing, AfterburnerPath);
                AppendMissing(missing, ConsolePath);
                AppendMissing(missing, HoloTargetPath);

                CreateMetadata(root.transform);
                CreatePromotionLights(root.transform);
                CreateBounds(root);

                Directory.CreateDirectory("Assets/HapaBlackHorizon/Prefabs/Generated");
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, TargetPrefabPath, out var success);
                AssetDatabase.ImportAsset(TargetPrefabPath, ImportAssetOptions.ForceUpdate);
                AssetDatabase.SaveAssets();

                WriteReport(success && prefab != null && moduleCount == 5 && missing.Length == 0, moduleCount, missing.ToString(), null);
                if (!success || prefab == null || moduleCount != 5 || missing.Length > 0)
                {
                    EditorApplication.Exit(1);
                    return;
                }

                Debug.Log("Generated ship prefab promotion wrote " + TargetPrefabPath);
            }
            catch (Exception exc)
            {
                WriteReport(false, moduleCount, missing.ToString(), exc.ToString());
                Debug.LogException(exc);
                EditorApplication.Exit(1);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static int InstantiateModule(string path, Transform parent, string name, Vector3 localPosition, Vector3 localEulerAngles, Vector3 localScale)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                return 0;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = name;
            instance.transform.SetParent(parent, false);
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = Quaternion.Euler(localEulerAngles);
            instance.transform.localScale = localScale;
            return 1;
        }

        private static void AppendMissing(StringBuilder missing, string path)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                return;
            }

            if (missing.Length > 0)
            {
                missing.Append("|");
            }
            missing.Append(path);
        }

        private static void CreateMetadata(Transform parent)
        {
            var metadata = new GameObject("BH_PromotionMetadata");
            metadata.transform.SetParent(parent, false);
            metadata.transform.localPosition = new Vector3(0f, 2.15f, -2.15f);
            metadata.transform.localRotation = Quaternion.Euler(18f, 0f, 0f);

            var text = metadata.AddComponent<TextMesh>();
            text.text = "hapa-telemetry-node\nAWACS Telemetry Picket\nRecipe: telemetry_picket_awacs_v001\nSource: hapa-ship-card-hapa-telemetry-node";
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 28;
            text.characterSize = 0.032f;
            text.color = new Color(0.35f, 0.95f, 1f, 1f);

            var source = new GameObject("BH_SourceRecipe_recipe_hapa_telemetry_picket_awacs_v001");
            source.transform.SetParent(parent, false);

            var card = new GameObject("BH_SourceCard_hapa-ship-card-hapa-telemetry-node");
            card.transform.SetParent(parent, false);

            var authority = new GameObject("BH_AuthorityGrant_human-authorization-grant-2026-05-31");
            authority.transform.SetParent(parent, false);
        }

        private static void CreatePromotionLights(Transform parent)
        {
            var key = new GameObject("BH_PromotionKeyLight");
            key.transform.SetParent(parent, false);
            key.transform.localPosition = new Vector3(-2.8f, 3.6f, -2.5f);
            var keyLight = key.AddComponent<Light>();
            keyLight.type = LightType.Point;
            keyLight.color = new Color(0.55f, 0.95f, 1f, 1f);
            keyLight.intensity = 2.1f;
            keyLight.range = 10f;
            keyLight.shadows = LightShadows.None;

            var rim = new GameObject("BH_RareCyanRimLight");
            rim.transform.SetParent(parent, false);
            rim.transform.localPosition = new Vector3(2.6f, 2.4f, 2.8f);
            var rimLight = rim.AddComponent<Light>();
            rimLight.type = LightType.Point;
            rimLight.color = new Color(0.2f, 0.85f, 1f, 1f);
            rimLight.intensity = 1.45f;
            rimLight.range = 8.5f;
            rimLight.shadows = LightShadows.None;
        }

        private static void CreateBounds(GameObject root)
        {
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 1.4f, 0f);
            collider.size = new Vector3(7.5f, 4.8f, 8.5f);
        }

        private static void WriteReport(bool success, int moduleCount, string missing, string error)
        {
            var json = "{\n" +
                       "  \"generatedAt\":\"" + DateTime.UtcNow.ToString("O") + "\",\n" +
                       "  \"success\":" + (success ? "true" : "false") + ",\n" +
                       "  \"targetPrefabPath\":\"" + JsonEscape(TargetPrefabPath) + "\",\n" +
                       "  \"recipeId\":\"recipe_hapa_telemetry_picket_awacs_v001\",\n" +
                       "  \"targetNodeId\":\"hapa-telemetry-node\",\n" +
                       "  \"sourceCardId\":\"hapa-ship-card-hapa-telemetry-node\",\n" +
                       "  \"moduleCount\":" + moduleCount + ",\n" +
                       "  \"expectedModuleCount\":5,\n" +
                       "  \"missingModules\":\"" + JsonEscape(missing) + "\",\n" +
                       "  \"error\":\"" + JsonEscape(error ?? string.Empty) + "\"\n" +
                       "}\n";
            File.WriteAllText(ReportPath, json);
        }

        private static string JsonEscape(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }
    }
}
