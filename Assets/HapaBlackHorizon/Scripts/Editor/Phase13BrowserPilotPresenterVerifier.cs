using System;
using System.IO;
using System.Text;
using HapaBlackHorizon.Interaction;
using HapaBlackHorizon.Runtime;
using UnityEditor;
using UnityEngine;

namespace HapaBlackHorizon.EditorVerification
{
    public static class Phase13BrowserPilotPresenterVerifier
    {
        public const string ReportPath = "Assets/HapaBlackHorizon/Data/Generated/phase13_unity_browser_pilot_presenter_verifier.json";

        [MenuItem("Hapa/Black Horizon/Verify Phase 13 Browser Pilot Presenters")]
        public static void Run()
        {
            try
            {
                var result = Verify();
                WriteReport(result);
                Debug.Log("[Phase13BrowserPilotPresenterVerifier] PASS: " + result.presenterCount + " presenters, " +
                          result.roomMarkerCount + " room markers, " + result.presenterRows.Length + " rows.");

                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(0);
                }
            }
            catch (Exception exception)
            {
                TryWriteFailureReport(exception);
                Debug.LogError("[Phase13BrowserPilotPresenterVerifier] FAIL: " + exception);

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
            var rootObject = new GameObject("Phase13BrowserPilotPresenterVerifier_Root");

            try
            {
                var hubLoader = rootObject.AddComponent<UnityGeneratedDataHubLoader>();
                var hub = hubLoader.LoadDataHub(required: true);
                var artifact = hub.FindArtifact(Phase13BrowserPilotPresenterPlanLoader.ArtifactId);
                Require(artifact != null, "Unity generated data hub does not index " + Phase13BrowserPilotPresenterPlanLoader.ArtifactId + ".");
                Require(artifact.sourceExists, "Phase 13 presenter-plan source artifact is missing from the generated data hub.");
                Require(artifact.unityCopyExists, "Phase 13 presenter-plan Unity copy is missing from the generated data hub.");
                Require(artifact.unityCopyMatchesSource, "Phase 13 presenter-plan Unity copy hash does not match the source artifact.");

                var planLoader = rootObject.AddComponent<Phase13BrowserPilotPresenterPlanLoader>();
                var plan = planLoader.LoadPlan(required: true);
                var expectedBrowserPilots = plan.browserPilots != null ? plan.browserPilots.Length : 0;
                var expectedPresenterRows = plan.summary.seedPresenterRowCount + expectedBrowserPilots;
                var expectedRoomMarkers = ExpectedRoomMarkerCount(plan);
                Require(expectedBrowserPilots >= 4, "Expected at least 4 browser pilots in the plan.");
                Require(plan.summary.browserPilotCount == expectedBrowserPilots, "Browser-pilot summary count does not match records.");
                Require(plan.summary.requiredPresenterRowCount == expectedPresenterRows, "Expected " + expectedPresenterRows + " required presenter rows.");
                Require(plan.summary.requiredRoomMarkerCount == expectedRoomMarkers, "Expected " + expectedRoomMarkers + " required room markers.");
                Require(plan.summary.sourceBehaviorEquivalenceVerifiedCount == 0, "Source behavior equivalence must remain unclaimed.");
                Require(plan.summary.physicalPhoneAcceptedCount == 0, "Physical phone acceptance must remain unclaimed.");
                Require(plan.summary.fullParityClaims == 0, "Full parity must remain unclaimed.");
                Require(!plan.safety.unityRuntimeVerified, "Plan safety must not claim Unity runtime verification.");
                Require(!plan.safety.fullParityClaimed, "Plan safety must not claim full parity.");

                var parityLoader = rootObject.AddComponent<Phase12ShipParityLoader>();
                var parity = parityLoader.LoadParity(required: true);
                var hud = rootObject.AddComponent<Phase12ShipParityHud>();
                hud.Configure(parityLoader, null);
                var presenterRows = hud.BuildPresenterRows(plan.presenterBaseline.requiredProbeNodes);
                Require(presenterRows.Length == expectedPresenterRows, "Expected " + expectedPresenterRows + " Phase 13 presenter rows, found " + presenterRows.Length + ".");
                Require(CountRowsContaining(presenterRows, "browser_walkable_pilot") == expectedBrowserPilots, "Expected " + expectedBrowserPilots + " browser-pilot presenter rows.");
                Require(CountRowsContaining(presenterRows, "acceptance_pending") == expectedBrowserPilots, "Expected " + expectedBrowserPilots + " acceptance-pending browser-pilot rows.");
                Require(Contains(presenterRows[0], "runtime_walkable_reference_seed"), "First row should keep seed anchor status.");
                Require(Contains(presenterRows[1], "Unity verified"), "Second row should keep Unity-verified seed anchor status.");

                var selection = rootObject.AddComponent<ShipSelectionController>();
                var navigator = rootObject.AddComponent<HapaShipInteriorNavigator>();
                var inputRouter = rootObject.AddComponent<HapaInputRouter>();
                navigator.Configure(inputRouter, selection);

                var presenterRoot = rootObject.AddComponent<Phase13BrowserPilotPresenterRoot>();
                presenterRoot.Configure(planLoader, parityLoader, inputRouter, selection, rootObject.transform, null);
                Require(presenterRoot.PresenterCount == expectedBrowserPilots, "Expected " + expectedBrowserPilots + " runtime-only browser-pilot presenters, found " + presenterRoot.PresenterCount + ".");
                Require(presenterRoot.RoomMarkerCount == expectedRoomMarkers, "Expected " + expectedRoomMarkers + " browser-pilot room markers, found " + presenterRoot.RoomMarkerCount + ".");

                inputRouter.RefreshShipsFromScene();
                var commandTargets = 0;
                for (var i = 0; i < plan.browserPilots.Length; i++)
                {
                    var pilot = plan.browserPilots[i];
                    var presenter = presenterRoot.FindPresenter(pilot.nodeId);
                    Require(presenter != null, "Missing presenter for " + pilot.nodeId + ".");
                    Require(presenter.ShipView != null, "Presenter has no NodeShipView for " + pilot.nodeId + ".");
                    Require(presenter.ShipView.HasWalkableInterior, "Presenter ship has no walkable interior for " + pilot.nodeId + ".");
                    Require(presenter.RoomMarkerCount == 4, "Expected 4 room markers for " + pilot.nodeId + ", found " + presenter.RoomMarkerCount + ".");
                    Require(string.Equals(presenter.UnityRuntimeStatus, "acceptance_pending", StringComparison.OrdinalIgnoreCase), pilot.nodeId + " must remain Unity acceptance_pending.");
                    Require(string.Equals(presenter.CurrentParityTier, "browser_walkable_pilot", StringComparison.OrdinalIgnoreCase), pilot.nodeId + " must remain browser_walkable_pilot.");
                    Require(!string.IsNullOrWhiteSpace(presenter.CardId), pilot.nodeId + " should expose a card id.");
                    Require(!string.IsNullOrWhiteSpace(presenter.ProfileId), pilot.nodeId + " should expose a profile id.");
                    Require(!string.IsNullOrWhiteSpace(presenter.HullFamily), pilot.nodeId + " should expose a hull family.");
                    Require(presenterRoot.ContainsSafeTarget(pilot.nodeId), pilot.nodeId + " should be available as a safe target id.");

                    var selected = inputRouter.SubmitPhoneCommand(
                        "SelectShip",
                        pilot.nodeId,
                        provenance: "Phase 13 verifier safe target check.");
                    Require(selected, "SelectShip command did not parse for " + pilot.nodeId + ".");
                    Require(inputRouter.SelectedShip != null && string.Equals(inputRouter.SelectedShip.Node?.id, pilot.nodeId, StringComparison.OrdinalIgnoreCase),
                        "SelectShip command did not select " + pilot.nodeId + ".");

                    var entered = inputRouter.SubmitPhoneCommand(
                        "EnterInterior",
                        pilot.nodeId,
                        provenance: "Phase 13 verifier interior target check.");
                    Require(entered, "EnterInterior command did not parse for " + pilot.nodeId + ".");
                    Require(navigator.ActiveInteriorShip != null && string.Equals(navigator.ActiveInteriorShip.Node?.id, pilot.nodeId, StringComparison.OrdinalIgnoreCase),
                        "EnterInterior command did not activate " + pilot.nodeId + ".");
                    inputRouter.SubmitPhoneCommand("ExitInterior", pilot.nodeId, provenance: "Phase 13 verifier interior exit.");
                    commandTargets++;
                }

                Require(!inputRouter.SubmitPhoneCommand("DeleteRepository", "hapa"), "Unsupported authority-crossing command should be rejected.");

                return new VerificationResult
                {
                    ok = true,
                    generatedAt = DateTime.UtcNow.ToString("O"),
                    loadedPlanPath = planLoader.LoadedPlanPath,
                    loadedParityPath = parityLoader.LoadedParityPath,
                    hubIndexed = artifact != null,
                    hubSourceExists = artifact != null && artifact.sourceExists,
                    hubUnityCopyExists = artifact != null && artifact.unityCopyExists,
                    hubUnityCopyMatchesSource = artifact != null && artifact.unityCopyMatchesSource,
                    browserPilots = plan.browserPilots.Length,
                    requiredPresenterRows = plan.summary.requiredPresenterRowCount,
                    presenterRows = presenterRows,
                    presenterCount = presenterRoot.PresenterCount,
                    roomMarkerCount = presenterRoot.RoomMarkerCount,
                    commandTargetCount = commandTargets,
                    unityRuntimeSeedCount = plan.summary.currentUnityRuntimeSeedCount,
                    unityPendingCount = plan.summary.currentUnityPendingCount,
                    sourceBehaviorEquivalenceVerifiedCount = plan.summary.sourceBehaviorEquivalenceVerifiedCount,
                    physicalPhoneAcceptedCount = plan.summary.physicalPhoneAcceptedCount,
                    fullParityClaims = plan.summary.fullParityClaims,
                    prefabWrites = plan.summary.prefabWrites,
                    persistentSceneWrites = plan.summary.persistentSceneWrites,
                    parityNodes = parity.nodes.Length
                };
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(rootObject);
            }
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
                    "  \"verifier\": \"phase13-browser-pilot-presenter\",\n" +
                    "  \"error\": " + JsonString(exception.Message) + "\n" +
                    "}\n",
                    Encoding.UTF8);
                AssetDatabase.ImportAsset(ReportPath);
            }
            catch (Exception writeException)
            {
                Debug.LogWarning("[Phase13BrowserPilotPresenterVerifier] Could not write failure report: " + writeException.Message);
            }
        }

        private static string BuildReportJson(VerificationResult result)
        {
            var builder = new StringBuilder();
            builder.AppendLine("{");
            builder.AppendLine("  \"ok\": true,");
            builder.AppendLine("  \"generatedAt\": " + JsonString(result.generatedAt) + ",");
            builder.AppendLine("  \"verifier\": \"phase13-browser-pilot-presenter\",");
            builder.AppendLine("  \"artifactId\": " + JsonString(Phase13BrowserPilotPresenterPlanLoader.ArtifactId) + ",");
            builder.AppendLine("  \"loadedPlanPath\": " + JsonString(result.loadedPlanPath) + ",");
            builder.AppendLine("  \"loadedParityPath\": " + JsonString(result.loadedParityPath) + ",");
            builder.AppendLine("  \"hub\": {");
            builder.AppendLine("    \"indexed\": " + JsonBool(result.hubIndexed) + ",");
            builder.AppendLine("    \"sourceExists\": " + JsonBool(result.hubSourceExists) + ",");
            builder.AppendLine("    \"unityCopyExists\": " + JsonBool(result.hubUnityCopyExists) + ",");
            builder.AppendLine("    \"unityCopyMatchesSource\": " + JsonBool(result.hubUnityCopyMatchesSource));
            builder.AppendLine("  },");
            builder.AppendLine("  \"presenter\": {");
            builder.AppendLine("    \"browserPilots\": " + result.browserPilots + ",");
            builder.AppendLine("    \"requiredPresenterRows\": " + result.requiredPresenterRows + ",");
            builder.AppendLine("    \"presenterRowCount\": " + result.presenterRows.Length + ",");
            builder.AppendLine("    \"presenterRows\": " + JsonStringArray(result.presenterRows) + ",");
            builder.AppendLine("    \"runtimePresenterCount\": " + result.presenterCount + ",");
            builder.AppendLine("    \"roomMarkerCount\": " + result.roomMarkerCount + ",");
            builder.AppendLine("    \"commandTargetCount\": " + result.commandTargetCount);
            builder.AppendLine("  },");
            builder.AppendLine("  \"truthBoundaries\": {");
            builder.AppendLine("    \"unityRuntimeSeedCount\": " + result.unityRuntimeSeedCount + ",");
            builder.AppendLine("    \"unityPendingCount\": " + result.unityPendingCount + ",");
            builder.AppendLine("    \"sourceBehaviorEquivalenceVerifiedCount\": " + result.sourceBehaviorEquivalenceVerifiedCount + ",");
            builder.AppendLine("    \"physicalPhoneAcceptedCount\": " + result.physicalPhoneAcceptedCount + ",");
            builder.AppendLine("    \"fullParityClaims\": " + result.fullParityClaims + ",");
            builder.AppendLine("    \"prefabWrites\": " + JsonBool(result.prefabWrites) + ",");
            builder.AppendLine("    \"persistentSceneWrites\": " + JsonBool(result.persistentSceneWrites));
            builder.AppendLine("  },");
            builder.AppendLine("  \"parityNodes\": " + result.parityNodes);
            builder.AppendLine("}");
            return builder.ToString();
        }

        private static int CountRowsContaining(string[] rows, string expected)
        {
            var count = 0;
            for (var i = 0; i < rows.Length; i++)
            {
                if (Contains(rows[i], expected))
                {
                    count++;
                }
            }

            return count;
        }

        private static int ExpectedRoomMarkerCount(Phase13BrowserPilotPresenterPlanDocument plan)
        {
            var count = 0;
            if (plan?.browserPilots == null)
            {
                return count;
            }

            for (var i = 0; i < plan.browserPilots.Length; i++)
            {
                count += plan.browserPilots[i]?.roomCount ?? 0;
            }

            return count;
        }

        private static bool Contains(string value, string expected)
        {
            return value != null && value.IndexOf(expected, StringComparison.OrdinalIgnoreCase) >= 0;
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
            public string loadedPlanPath;
            public string loadedParityPath;
            public bool hubIndexed;
            public bool hubSourceExists;
            public bool hubUnityCopyExists;
            public bool hubUnityCopyMatchesSource;
            public int browserPilots;
            public int requiredPresenterRows;
            public string[] presenterRows = Array.Empty<string>();
            public int presenterCount;
            public int roomMarkerCount;
            public int commandTargetCount;
            public int unityRuntimeSeedCount;
            public int unityPendingCount;
            public int sourceBehaviorEquivalenceVerifiedCount;
            public int physicalPhoneAcceptedCount;
            public int fullParityClaims;
            public bool prefabWrites;
            public bool persistentSceneWrites;
            public int parityNodes;
        }
    }
}
