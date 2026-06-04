using System;
using System.IO;
using System.Text;
using HapaBlackHorizon.Interaction;
using HapaBlackHorizon.Runtime;
using UnityEditor;
using UnityEngine;

namespace HapaBlackHorizon.EditorVerification
{
    public static class Phase8PhoneCameraCommandVerifier
    {
        public const string ReportPath = "Assets/HapaBlackHorizon/Data/Generated/phase8_phone_camera_command_verifier.json";

        [MenuItem("Hapa/Black Horizon/Verify Phase 8 Phone Camera Command")]
        public static void Run()
        {
            try
            {
                var result = Verify();
                WriteReport(result);
                Debug.Log("[Phase8PhoneCameraCommandVerifier] PASS: SetInteriorCameraPose accepted and restored camera, report " + ReportPath + ".");

                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(0);
                }
            }
            catch (Exception exception)
            {
                TryWriteFailureReport(exception);
                Debug.LogError("[Phase8PhoneCameraCommandVerifier] FAIL: " + exception);

                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                    return;
                }

                throw;
            }
        }

        private static VerificationResult Verify()
        {
            var cameraObject = new GameObject("Phase8PhoneCameraVerifier_Camera");
            var shipObject = new GameObject("Phase8PhoneCameraVerifier_Ship");
            var routerObject = new GameObject("Phase8PhoneCameraVerifier_Router");
            var navigatorObject = new GameObject("Phase8PhoneCameraVerifier_Navigator");

            try
            {
                cameraObject.tag = "MainCamera";
                var camera = cameraObject.AddComponent<Camera>();
                camera.transform.SetPositionAndRotation(new Vector3(18f, 7f, -22f), Quaternion.Euler(14f, -28f, 0f));
                camera.fieldOfView = 61f;
                camera.nearClipPlane = 0.3f;
                var selector = cameraObject.AddComponent<ShipSelectionController>();

                var node = new FleetNode
                {
                    id = "hapa-telemetry-node",
                    displayName = "Hapa Telemetry Node",
                    shipClass = "Sensor Picket",
                    rarity = "rare",
                    status = "live_observation",
                    rooms = new[] { "Bridge", "Telemetry", "Operations" },
                    duties = new[] { "Health Patrol", "Signal Sweep" }
                };
                var ship = shipObject.AddComponent<NodeShipView>();
                ship.Initialize(node);

                var router = routerObject.AddComponent<HapaInputRouter>();
                var navigator = navigatorObject.AddComponent<HapaShipInteriorNavigator>();
                navigator.Configure(router, selector);
                router.RefreshShipsFromScene();
                router.SelectShip(ship);

                var outsidePosition = camera.transform.position;
                var outsideRotation = camera.transform.rotation;
                var outsideFieldOfView = camera.fieldOfView;
                var outsideNearClipPlane = camera.nearClipPlane;

                var entered = router.SubmitPhoneCommand(
                    "EnterInterior",
                    "hapa-telemetry-node",
                    provenance: "Phase 8 verifier setup enter. Runtime-only editor verifier; no scene or prefab mutation.");
                Require(entered, "EnterInterior did not parse through the phone command path.");
                Require(navigator.ActiveInteriorShip == ship, "EnterInterior did not activate the verifier ship interior.");

                var basePosition = camera.transform.position;
                var baseRotation = camera.transform.rotation;

                var accepted = router.SubmitJsonCommand(BuildCameraCommandJson());
                Require(accepted, "SetInteriorCameraPose JSON was rejected by HapaInputRouter.");
                Require(router.SelectedShip == ship, "SetInteriorCameraPose did not preserve selected target ship.");
                Require(navigator.ActiveInteriorShip == ship, "SetInteriorCameraPose did not preserve active interior ship.");

                var localOffset = Quaternion.Inverse(baseRotation) * (camera.transform.position - basePosition);
                Require(Mathf.Abs(localOffset.x) <= 0.241f, "Phone camera X offset exceeded clamp: " + localOffset.x.ToString("0.###"));
                Require(Mathf.Abs(localOffset.y) <= 0.241f, "Phone camera Y offset exceeded clamp: " + localOffset.y.ToString("0.###"));
                Require(Mathf.Abs(localOffset.z) <= 0.241f, "Phone camera Z offset exceeded clamp: " + localOffset.z.ToString("0.###"));

                var localEuler = NormalizeEuler((Quaternion.Inverse(baseRotation) * camera.transform.rotation).eulerAngles);
                Require(Mathf.Abs(localEuler.y) <= 78.2f, "Phone camera yaw exceeded clamp: " + localEuler.y.ToString("0.###"));
                Require(Mathf.Abs(localEuler.x) <= 42.2f, "Phone camera pitch exceeded clamp: " + localEuler.x.ToString("0.###"));
                Require(Mathf.Abs(localEuler.z) <= 14.2f, "Phone camera roll exceeded clamp: " + localEuler.z.ToString("0.###"));

                navigator.ExitInterior();
                Require(navigator.ActiveInteriorShip == null, "ExitInterior did not clear active interior ship.");
                Require(Vector3.Distance(camera.transform.position, outsidePosition) <= 0.001f, "ExitInterior did not restore outside camera position.");
                Require(Quaternion.Angle(camera.transform.rotation, outsideRotation) <= 0.1f, "ExitInterior did not restore outside camera rotation.");
                Require(Mathf.Abs(camera.fieldOfView - outsideFieldOfView) <= 0.001f, "ExitInterior did not restore field of view.");
                Require(Mathf.Abs(camera.nearClipPlane - outsideNearClipPlane) <= 0.001f, "ExitInterior did not restore near clip plane.");

                return new VerificationResult
                {
                    ok = true,
                    generatedAt = DateTime.UtcNow.ToString("O"),
                    command = nameof(HapaCommandType.SetInteriorCameraPose),
                    targetId = node.id,
                    jsonAccepted = accepted,
                    selectedTargetPreserved = router.SelectedShip == ship,
                    activeInteriorPreserved = navigator.ActiveInteriorShip == null,
                    yawDegrees = localEuler.y,
                    pitchDegrees = localEuler.x,
                    rollDegrees = localEuler.z,
                    localOffset = localOffset,
                    restoredOutsideCamera = true,
                    physicalPhoneAcceptanceClaimed = false,
                    sceneMutationClaimed = false,
                    prefabMutationClaimed = false
                };
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(navigatorObject);
                UnityEngine.Object.DestroyImmediate(routerObject);
                UnityEngine.Object.DestroyImmediate(shipObject);
                UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }

        private static string BuildCameraCommandJson()
        {
            return "{\n" +
                   "  \"commandId\": \"phase8-unity-phone-camera-command-verifier\",\n" +
                   "  \"createdAt\": \"" + DateTime.UtcNow.ToString("O") + "\",\n" +
                   "  \"command\": \"SetInteriorCameraPose\",\n" +
                   "  \"targetId\": \"hapa-telemetry-node\",\n" +
                   "  \"cardId\": \"phone-interior-camera\",\n" +
                   "  \"socketId\": \"interior-camera-look\",\n" +
                   "  \"orientationMode\": \"avatar-portrait\",\n" +
                   "  \"controlIntent\": \"phase8 verifier interior camera look\",\n" +
                   "  \"motionPrivacy\": \"local visual-control intent only; no GPS, identity, credential, repo, service, prefab, scene, canon, dataset, or generated asset mutation authority\",\n" +
                   "  \"sessionCode\": \"UNITY-VERIFY\",\n" +
                   "  \"provenance\": \"Phase 8 Unity verifier command. Runtime-only safe visual command; no physical-phone acceptance, scene mutation, prefab mutation, canon promotion, dataset write, or generated asset promotion.\",\n" +
                   "  \"motion\": {\n" +
                   "    \"source\": \"simulated-editor-verifier\",\n" +
                   "    \"permission\": \"simulator\",\n" +
                   "    \"sensorActive\": false,\n" +
                   "    \"yaw\": 120,\n" +
                   "    \"pitch\": 80,\n" +
                   "    \"roll\": -40,\n" +
                   "    \"x\": 100,\n" +
                   "    \"y\": -100,\n" +
                   "    \"z\": 100,\n" +
                   "    \"updatedAt\": \"" + DateTime.UtcNow.ToString("O") + "\"\n" +
                   "  }\n" +
                   "}";
        }

        private static void WriteReport(VerificationResult result)
        {
            var absolutePath = ProjectPath(ReportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(absolutePath));
            File.WriteAllText(absolutePath, BuildReportJson(result), Encoding.UTF8);
            AssetDatabase.ImportAsset(ReportPath);
        }

        private static void TryWriteFailureReport(Exception exception)
        {
            try
            {
                var absolutePath = ProjectPath(ReportPath);
                Directory.CreateDirectory(Path.GetDirectoryName(absolutePath));
                File.WriteAllText(
                    absolutePath,
                    "{\n" +
                    "  \"ok\": false,\n" +
                    "  \"generatedAt\": " + JsonString(DateTime.UtcNow.ToString("O")) + ",\n" +
                    "  \"verifier\": \"phase8-phone-camera-command\",\n" +
                    "  \"error\": " + JsonString(exception.Message) + "\n" +
                    "}\n",
                    Encoding.UTF8);
                AssetDatabase.ImportAsset(ReportPath);
            }
            catch (Exception writeException)
            {
                Debug.LogWarning("[Phase8PhoneCameraCommandVerifier] Could not write failure report: " + writeException.Message);
            }
        }

        private static string BuildReportJson(VerificationResult result)
        {
            var builder = new StringBuilder();
            builder.AppendLine("{");
            builder.AppendLine("  \"ok\": true,");
            builder.AppendLine("  \"generatedAt\": " + JsonString(result.generatedAt) + ",");
            builder.AppendLine("  \"verifier\": \"phase8-phone-camera-command\",");
            builder.AppendLine("  \"command\": " + JsonString(result.command) + ",");
            builder.AppendLine("  \"targetId\": " + JsonString(result.targetId) + ",");
            builder.AppendLine("  \"jsonAccepted\": " + JsonBool(result.jsonAccepted) + ",");
            builder.AppendLine("  \"selectedTargetPreserved\": " + JsonBool(result.selectedTargetPreserved) + ",");
            builder.AppendLine("  \"activeInteriorClearedAfterExit\": " + JsonBool(result.activeInteriorPreserved) + ",");
            builder.AppendLine("  \"cameraClamp\": {");
            builder.AppendLine("    \"yawDegrees\": " + JsonFloat(result.yawDegrees) + ",");
            builder.AppendLine("    \"pitchDegrees\": " + JsonFloat(result.pitchDegrees) + ",");
            builder.AppendLine("    \"rollDegrees\": " + JsonFloat(result.rollDegrees) + ",");
            builder.AppendLine("    \"localOffsetX\": " + JsonFloat(result.localOffset.x) + ",");
            builder.AppendLine("    \"localOffsetY\": " + JsonFloat(result.localOffset.y) + ",");
            builder.AppendLine("    \"localOffsetZ\": " + JsonFloat(result.localOffset.z));
            builder.AppendLine("  },");
            builder.AppendLine("  \"restoredOutsideCamera\": " + JsonBool(result.restoredOutsideCamera) + ",");
            builder.AppendLine("  \"physicalPhoneAcceptanceClaimed\": " + JsonBool(result.physicalPhoneAcceptanceClaimed) + ",");
            builder.AppendLine("  \"sceneMutationClaimed\": " + JsonBool(result.sceneMutationClaimed) + ",");
            builder.AppendLine("  \"prefabMutationClaimed\": " + JsonBool(result.prefabMutationClaimed));
            builder.AppendLine("}");
            return builder.ToString();
        }

        private static Vector3 NormalizeEuler(Vector3 euler)
        {
            return new Vector3(NormalizeAngle(euler.x), NormalizeAngle(euler.y), NormalizeAngle(euler.z));
        }

        private static float NormalizeAngle(float value)
        {
            while (value > 180f)
            {
                value -= 360f;
            }

            while (value < -180f)
            {
                value += 360f;
            }

            return value;
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static string ProjectPath(string assetPath)
        {
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            if (string.IsNullOrEmpty(projectRoot))
            {
                throw new DirectoryNotFoundException("Could not resolve Unity project root from Application.dataPath.");
            }

            return Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
        }

        private static string JsonBool(bool value)
        {
            return value ? "true" : "false";
        }

        private static string JsonFloat(float value)
        {
            return value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static string JsonString(string value)
        {
            return "\"" + (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r") + "\"";
        }

        [Serializable]
        private sealed class VerificationResult
        {
            public bool ok;
            public string generatedAt;
            public string command;
            public string targetId;
            public bool jsonAccepted;
            public bool selectedTargetPreserved;
            public bool activeInteriorPreserved;
            public float yawDegrees;
            public float pitchDegrees;
            public float rollDegrees;
            public Vector3 localOffset;
            public bool restoredOutsideCamera;
            public bool physicalPhoneAcceptanceClaimed;
            public bool sceneMutationClaimed;
            public bool prefabMutationClaimed;
        }
    }
}
