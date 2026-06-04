using System;
using System.IO;
using System.Text;
using HapaBlackHorizon.Runtime;
using UnityEditor;
using UnityEngine;

namespace HapaBlackHorizon.EditorVerification
{
    public static class Phase12ShipParityVerifier
    {
        public const string ReportPath = "Assets/HapaBlackHorizon/Data/Generated/phase12_unity_ship_parity_verifier.json";

        private static readonly string[] PresenterProbeNodes =
        {
            "hapa-dev-proto",
            "hapa-mlx-station",
            "hapa-drama"
        };

        [MenuItem("Hapa/Black Horizon/Verify Phase 12 Ship Parity")]
        public static void Run()
        {
            try
            {
                var result = Verify();
                WriteReport(result);
                Debug.Log("[Phase12ShipParityVerifier] PASS: " + result.verifiedNodes + " nodes, " +
                          result.presenterRows.Length + " presenter rows, report " + ReportPath + ".");

                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(0);
                }
            }
            catch (Exception exception)
            {
                TryWriteFailureReport(exception);
                Debug.LogError("[Phase12ShipParityVerifier] FAIL: " + exception);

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
            var hubObject = new GameObject("Phase12ShipParityVerifier_Hub");
            var parityObject = new GameObject("Phase12ShipParityVerifier_Parity");

            try
            {
                var hubLoader = hubObject.AddComponent<UnityGeneratedDataHubLoader>();
                var hub = hubLoader.LoadDataHub(required: true);
                var artifact = hub.FindArtifact(Phase12ShipParityLoader.ArtifactId);
                Require(artifact != null, "Unity generated data hub does not index " + Phase12ShipParityLoader.ArtifactId + ".");
                Require(artifact.sourceExists, "Phase 12 source artifact is missing from the generated data hub.");
                Require(artifact.unityCopyExists, "Phase 12 Unity copy is missing from the generated data hub.");
                Require(artifact.unityCopyMatchesSource, "Phase 12 Unity copy hash does not match the source artifact.");

                var parityLoader = parityObject.AddComponent<Phase12ShipParityLoader>();
                var parity = parityLoader.LoadParity(required: true);
                Require(parity.nodes.Length == 52, "Expected 52 Phase 12 node parity rows, found " + parity.nodes.Length + ".");
                Require(parity.requiredShipSystems.Length == 13, "Expected 13 required ship systems, found " + parity.requiredShipSystems.Length + ".");
                Require(parity.summary.functionallySpecifiedCount == 52, "Expected all 52 nodes to be functionally specified.");
                Require(parity.summary.runtimeShipCount >= 10, "Expected at least the 10 runtime seed ships.");
                Require(parity.summary.runtimeShipCount + parity.summary.prototypeShipCount == 52, "Expected runtime and prototype ship counts to sum to 52.");
                Require(parity.summary.walkableInteriorCount == parity.summary.runtimeShipCount, "Expected every browser/runtime ship to have a walkable browser interior.");
                Require(parity.summary.unityRuntimeFunctionalCount == 10, "Expected 10 Unity-verified runtime ships.");
                Require(parity.summary.unityRuntimePendingCount == 42, "Expected 42 Unity-pending or acceptance-pending ship entries.");
                Require(parity.summary.fullParityVerifiedCount == 0, "Expected zero full-parity claims until runtime and phone acceptance are verified.");
                Require(parity.safety.doNotClaimAllUnityWalkable, "Expected no-go safety flag for all-Unity-walkable claim.");
                Require(parity.safety.doNotClaimFullParityYet, "Expected no-go safety flag for full parity claim.");

                var requiredSystemCompleteNodes = CountNodesWithAllRequiredSystems(parity);
                Require(requiredSystemCompleteNodes == 52, "Expected every node to expose the required ship systems, found " + requiredSystemCompleteNodes + ".");

                var hud = parityObject.AddComponent<Phase12ShipParityHud>();
                hud.Configure(parityLoader, null);
                var presenterRows = hud.BuildPresenterRows(PresenterProbeNodes);
                Require(presenterRows.Length == 3, "Expected 3 Phase 12 presenter rows, found " + presenterRows.Length + ".");
                Require(Contains(presenterRows[0], "runtime_walkable_reference_seed"), "Presenter row for hapa-dev-proto did not expose runtime seed status.");
                Require(Contains(presenterRows[1], "Unity verified"), "Presenter row for hapa-mlx-station did not expose Unity verified status.");
                Require(Contains(presenterRows[2], "browser_walkable_pilot"), "Presenter row for hapa-drama did not expose browser walkable pilot status.");
                Require(Contains(presenterRows[2], "acceptance_pending"), "Presenter row for hapa-drama did not expose Unity acceptance-pending status.");

                return new VerificationResult
                {
                    ok = true,
                    generatedAt = DateTime.UtcNow.ToString("O"),
                    loadedParityPath = parityLoader.LoadedParityPath,
                    hubIndexed = artifact != null,
                    hubSourceExists = artifact != null && artifact.sourceExists,
                    hubUnityCopyExists = artifact != null && artifact.unityCopyExists,
                    hubUnityCopyMatchesSource = artifact != null && artifact.unityCopyMatchesSource,
                    nodes = parity.summary.nodeCount,
                    verifiedNodes = parity.nodes.Length,
                    requiredSystems = parity.requiredShipSystems.Length,
                    requiredSystemCompleteNodes = requiredSystemCompleteNodes,
                    specified = parity.summary.functionallySpecifiedCount,
                    runtimeShips = parity.summary.runtimeShipCount,
                    prototypeShips = parity.summary.prototypeShipCount,
                    walkableInteriors = parity.summary.walkableInteriorCount,
                    unityRuntime = parity.summary.unityRuntimeFunctionalCount,
                    unityPending = parity.summary.unityRuntimePendingCount,
                    fullParity = parity.summary.fullParityVerifiedCount,
                    safetyNoFullParityClaim = parity.safety.doNotClaimFullParityYet,
                    safetyNoAllUnityWalkableClaim = parity.safety.doNotClaimAllUnityWalkable,
                    presenterTitle = Phase12ShipParityHud.PresenterTitle,
                    presenterRows = presenterRows
                };
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(hubObject);
                UnityEngine.Object.DestroyImmediate(parityObject);
            }
        }

        private static int CountNodesWithAllRequiredSystems(Phase12ShipParityDocument parity)
        {
            var count = 0;
            for (var nodeIndex = 0; nodeIndex < parity.nodes.Length; nodeIndex++)
            {
                var node = parity.nodes[nodeIndex];
                if (node == null)
                {
                    continue;
                }

                var complete = true;
                for (var systemIndex = 0; systemIndex < parity.requiredShipSystems.Length; systemIndex++)
                {
                    var requiredSystem = parity.requiredShipSystems[systemIndex];
                    if (requiredSystem == null || node.FindSystem(requiredSystem.id) == null)
                    {
                        complete = false;
                        break;
                    }
                }

                if (complete)
                {
                    count++;
                }
            }

            return count;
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
                    "  \"verifier\": \"phase12-unity-parity-loader-and-presenter\",\n" +
                    "  \"error\": " + JsonString(exception.Message) + "\n" +
                    "}\n",
                    Encoding.UTF8);
                AssetDatabase.ImportAsset(ReportPath);
            }
            catch (Exception writeException)
            {
                Debug.LogWarning("[Phase12ShipParityVerifier] Could not write failure report: " + writeException.Message);
            }
        }

        private static string BuildReportJson(VerificationResult result)
        {
            var builder = new StringBuilder();
            builder.AppendLine("{");
            builder.AppendLine("  \"ok\": true,");
            builder.AppendLine("  \"generatedAt\": " + JsonString(result.generatedAt) + ",");
            builder.AppendLine("  \"verifier\": \"phase12-unity-parity-loader-and-presenter\",");
            builder.AppendLine("  \"artifactId\": " + JsonString(Phase12ShipParityLoader.ArtifactId) + ",");
            builder.AppendLine("  \"loadedParityPath\": " + JsonString(result.loadedParityPath) + ",");
            builder.AppendLine("  \"hub\": {");
            builder.AppendLine("    \"indexed\": " + JsonBool(result.hubIndexed) + ",");
            builder.AppendLine("    \"sourceExists\": " + JsonBool(result.hubSourceExists) + ",");
            builder.AppendLine("    \"unityCopyExists\": " + JsonBool(result.hubUnityCopyExists) + ",");
            builder.AppendLine("    \"unityCopyMatchesSource\": " + JsonBool(result.hubUnityCopyMatchesSource));
            builder.AppendLine("  },");
            builder.AppendLine("  \"parity\": {");
            builder.AppendLine("    \"nodes\": " + result.nodes + ",");
            builder.AppendLine("    \"verifiedNodes\": " + result.verifiedNodes + ",");
            builder.AppendLine("    \"requiredSystems\": " + result.requiredSystems + ",");
            builder.AppendLine("    \"requiredSystemCompleteNodes\": " + result.requiredSystemCompleteNodes + ",");
            builder.AppendLine("    \"specified\": " + result.specified + ",");
            builder.AppendLine("    \"runtimeShips\": " + result.runtimeShips + ",");
            builder.AppendLine("    \"prototypeShips\": " + result.prototypeShips + ",");
            builder.AppendLine("    \"walkableInteriors\": " + result.walkableInteriors + ",");
            builder.AppendLine("    \"unityRuntime\": " + result.unityRuntime + ",");
            builder.AppendLine("    \"unityPending\": " + result.unityPending + ",");
            builder.AppendLine("    \"fullParity\": " + result.fullParity + ",");
            builder.AppendLine("    \"safetyNoFullParityClaim\": " + JsonBool(result.safetyNoFullParityClaim) + ",");
            builder.AppendLine("    \"safetyNoAllUnityWalkableClaim\": " + JsonBool(result.safetyNoAllUnityWalkableClaim));
            builder.AppendLine("  },");
            builder.AppendLine("  \"presenter\": {");
            builder.AppendLine("    \"title\": " + JsonString(result.presenterTitle) + ",");
            builder.AppendLine("    \"rowCount\": " + result.presenterRows.Length + ",");
            builder.AppendLine("    \"rows\": " + JsonStringArray(result.presenterRows));
            builder.AppendLine("  }");
            builder.AppendLine("}");
            return builder.ToString();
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

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static bool Contains(string value, string expected)
        {
            return value != null && value.IndexOf(expected, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string JsonBool(bool value)
        {
            return value ? "true" : "false";
        }

        private static string JsonStringArray(string[] values)
        {
            if (values == null || values.Length == 0)
            {
                return "[]";
            }

            var builder = new StringBuilder();
            builder.Append("[");
            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(", ");
                }

                builder.Append(JsonString(values[i]));
            }

            builder.Append("]");
            return builder.ToString();
        }

        private static string JsonString(string value)
        {
            if (value == null)
            {
                return "null";
            }

            return "\"" + value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n") + "\"";
        }

        private sealed class VerificationResult
        {
            public bool ok;
            public string generatedAt;
            public string loadedParityPath;
            public bool hubIndexed;
            public bool hubSourceExists;
            public bool hubUnityCopyExists;
            public bool hubUnityCopyMatchesSource;
            public int nodes;
            public int verifiedNodes;
            public int requiredSystems;
            public int requiredSystemCompleteNodes;
            public int specified;
            public int runtimeShips;
            public int prototypeShips;
            public int walkableInteriors;
            public int unityRuntime;
            public int unityPending;
            public int fullParity;
            public bool safetyNoFullParityClaim;
            public bool safetyNoAllUnityWalkableClaim;
            public string presenterTitle;
            public string[] presenterRows = Array.Empty<string>();
        }
    }
}
