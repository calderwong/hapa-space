using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HapaBlackHorizon.Demo;
using HapaBlackHorizon.Interaction;
using HapaBlackHorizon.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HapaBlackHorizon.EditorVerification
{
    [InitializeOnLoad]
    public static class HapaBlackHorizonBatchVerifier
    {
        private const string ScenePath = "Assets/HapaBlackHorizon/Scenes/HapaBlackHorizonFleetMVP.unity";
        private const string ReportPath = "/tmp/hapa_red_green_scene_wiring_report.json";
        private const string RuntimeProbePath = "/tmp/hapa_black_horizon_runtime_probe.json";
        private const string FullSmokeReportPath = "/tmp/hapa_black_horizon_full_smoke_report.json";
        private const string ActiveKey = "HapaBlackHorizon.BatchVerifier.Active";
        private const string StartedAtKey = "HapaBlackHorizon.BatchVerifier.StartedAt";
        private const string EditSummaryKey = "HapaBlackHorizon.BatchVerifier.EditSummary";

        private static bool playCheckComplete;
        private static int exitCode;

        static HapaBlackHorizonBatchVerifier()
        {
            ClearStaleBatchSession();
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        public static void RunRedGreenSceneWiring()
        {
            File.WriteAllText(ReportPath, "{\"status\":\"started\"}\n");
            var editSummary = VerifyEditScene();
            SessionState.SetString(EditSummaryKey, editSummary);
            SessionState.SetBool(ActiveKey, true);
            SessionState.SetFloat(StartedAtKey, (float)EditorApplication.timeSinceStartup);
            playCheckComplete = false;
            exitCode = editSummary.Contains("\"failures\":[]", StringComparison.Ordinal) ? 0 : 1;
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("Hapa/Black Horizon/Run Runtime Smoke Probe")]
        public static void RunRuntimeSmokeProbe()
        {
            if (!EditorApplication.isPlaying)
            {
                File.WriteAllText(RuntimeProbePath, "{\"failures\":[\"Runtime smoke probe requires Play Mode.\"]}\n");
                Debug.LogWarning("Hapa Black Horizon runtime smoke probe requires Play Mode.");
                return;
            }

            var playSummary = VerifyBoundaryTelemetryPlayMode();
            File.WriteAllText(RuntimeProbePath, playSummary + "\n");
            Debug.Log("Hapa Black Horizon runtime smoke probe wrote " + RuntimeProbePath + ".");
        }

        [MenuItem("Hapa/Black Horizon/Run Full Smoke Report")]
        public static void RunFullSmokeReport()
        {
            var editSummary = EditorApplication.isPlaying
                ? "{\"skipped\":true,\"reason\":\"Play Mode active; edit-scene verifier is covered by the batch verifier path.\"}"
                : VerifyEditScene();

            var playSummary = EditorApplication.isPlaying
                ? VerifyPlayMode()
                : "{\"failures\":[\"Full smoke play check requires Play Mode.\"]}";

            var report = "{\n" +
                         "  \"generatedAt\":\"" + DateTime.UtcNow.ToString("O") + "\",\n" +
                         "  \"scene\":\"" + ScenePath + "\",\n" +
                         "  \"editMode\":" + editSummary + ",\n" +
                         "  \"playMode\":" + playSummary + "\n" +
                         "}\n";

            File.WriteAllText(FullSmokeReportPath, report);
            Debug.Log("Hapa Black Horizon full smoke report wrote " + FullSmokeReportPath + ".");
        }

        private static string VerifyBoundaryTelemetryPlayMode()
        {
            var failures = new List<string>();
            var ships = UnityEngine.Object.FindObjectsByType<NodeShipView>(FindObjectsInactive.Exclude);
            var router = UnityEngine.Object.FindAnyObjectByType<HapaInputRouter>();
            var phoneBridge = UnityEngine.Object.FindAnyObjectByType<HapaPhoneDeckBridge>();
            var webSocketBridge = UnityEngine.Object.FindAnyObjectByType<HapaWebSocketCommandBridge>();
            var panel = UnityEngine.Object.FindAnyObjectByType<NodeCardPanel>();
            var socket = UnityEngine.Object.FindAnyObjectByType<CardSocketController>();
            var interiorNavigator = UnityEngine.Object.FindAnyObjectByType<HapaShipInteriorNavigator>();
            var gravityBoundary = UnityEngine.Object.FindAnyObjectByType<HapaGravityBoundaryController>();
            var overwatchEventLog = UnityEngine.Object.FindAnyObjectByType<OverwatchEventLogLoader>();
            var buildRecipeValidation = UnityEngine.Object.FindAnyObjectByType<BuildRecipeValidationLoader>();
            var buildRecipePromotion = UnityEngine.Object.FindAnyObjectByType<BuildRecipePromotionProtocolLoader>();
            var buildRecipePromotionDryRun = UnityEngine.Object.FindAnyObjectByType<BuildRecipePromotionDryRunLoader>();
            var buildRecipePreview = UnityEngine.Object.FindAnyObjectByType<BuildRecipePreviewAssembler>();
            var gameMatchLayer = UnityEngine.Object.FindAnyObjectByType<GameMatchLayerLoader>();
            var playableMatchLoop = UnityEngine.Object.FindAnyObjectByType<PlayableMatchLoopV3Controller>();
            var crewDutyReplay = UnityEngine.Object.FindAnyObjectByType<CrewDutyReplayLoader>();
            var runtimeStateLoader = UnityEngine.Object.FindAnyObjectByType<NodeRuntimeStateLoader>();
            var nodeSockets = UnityEngine.Object.FindObjectsByType<HapaNodeControlSocket>(FindObjectsInactive.Include);
            var canon = VerifyCanonSceneAlpha(failures);

            if (ships.Length != 10)
            {
                failures.Add("Expected 10 spawned NodeShipView ships, found " + ships.Length + ".");
            }

            if (router == null || phoneBridge == null || webSocketBridge == null || panel == null || socket == null || interiorNavigator == null || gravityBoundary == null)
            {
                failures.Add("Runtime probe is missing router, phone bridge, WebSocket bridge, node card panel, telemetry socket, interior navigator, or gravity boundary.");
                return Json(failures, "\"spawnedShips\":" + ships.Length);
            }

            var nodeTelemetryCount = CountNodeTelemetrySurfaces(ships);
            if (nodeTelemetryCount != ships.Length)
            {
                failures.Add("Expected every spawned Hapa ship to expose node control telemetry, found " + nodeTelemetryCount + " of " + ships.Length + ".");
            }

            var statProfileShips = CountStatProfileShips(ships);
            var statProfileFocusStatShips = CountStatProfileFocusStatShips(ships);
            var statProfileProvenanceShips = CountStatProfileProvenanceShips(ships);
            if (statProfileShips != ships.Length ||
                statProfileFocusStatShips != ships.Length ||
                statProfileProvenanceShips != ships.Length)
            {
                failures.Add("Expected every spawned Hapa ship to expose designer-readable statProfile data. profiles=" +
                             statProfileShips +
                             ", focus=" + statProfileFocusStatShips +
                             ", provenance=" + statProfileProvenanceShips +
                             ", ships=" + ships.Length + ".");
            }

            var roomPanelBackedShips = CountRoomPanelBackedShips(ships);
            if (roomPanelBackedShips != ships.Length)
            {
                failures.Add("Expected every spawned Hapa ship to bind room panel presets, found " + roomPanelBackedShips + " of " + ships.Length + ".");
            }

            var roomPanelSurfaces = CountRoomPanelSurfaces(ships);
            var realLocalRoomPanels = CountRealLocalRoomPanels(ships);
            var openableRoomPanels = CountOpenableRoomPanels(ships);
            var operationalRoomPanelGroupShips = CountOperationalRoomPanelGroupShips(ships);
            var roomPanelProvenanceSurfaces = CountRoomPanelProvenanceSurfaces(ships);
            var roomWayfindingMarkers = CountRoomWayfindingMarkers(ships);
            var roomWayfindingPresetBackedMarkers = CountRoomWayfindingPresetBackedMarkers(ships);
            var roomWayfindingGroupContextMarkers = CountRoomWayfindingGroupContextMarkers(ships);
            var roomWayfindingGroupShips = CountRoomWayfindingGroupShips(ships);
            if (roomPanelSurfaces < 1 || realLocalRoomPanels < 1 || openableRoomPanels < 1)
            {
                failures.Add("Expected at least one displayed/openable real local room panel surface.");
            }
            if (operationalRoomPanelGroupShips < 2 || roomPanelProvenanceSurfaces < roomPanelSurfaces)
            {
                failures.Add("Expected dev and telemetry room panels to expose grouped, provenance-labeled operations. groupedShips=" +
                             operationalRoomPanelGroupShips + ", provenance=" + roomPanelProvenanceSurfaces + ", surfaces=" + roomPanelSurfaces + ".");
            }
            if (roomWayfindingMarkers < ships.Length * 3 ||
                roomWayfindingPresetBackedMarkers < roomWayfindingMarkers ||
                roomWayfindingGroupContextMarkers < roomWayfindingMarkers ||
                roomWayfindingGroupShips < 2)
            {
                failures.Add("Expected runtime room wayfinding markers with preset/group context. markers=" +
                             roomWayfindingMarkers +
                             ", presetBacked=" + roomWayfindingPresetBackedMarkers +
                             ", groupContext=" + roomWayfindingGroupContextMarkers +
                             ", groupShips=" + roomWayfindingGroupShips + ".");
            }

            var runtimeStateShips = CountRuntimeStateShips(ships);
            if (runtimeStateShips < 2)
            {
                failures.Add("Expected at least dev-proto and telemetry node to load runtime state, found " + runtimeStateShips + " runtime-backed ships.");
            }

            var runtimeRefreshPolicyLoaded = HasRuntimeRefreshPolicy(runtimeStateLoader);
            var runtimeRefreshFreshShips = CountRuntimeRefreshFreshShips(ships);
            var runtimeRefreshTimestampedShips = CountRuntimeRefreshTimestampedShips(ships);
            var runtimeRefreshReadOnlyShips = CountRuntimeRefreshReadOnlyShips(ships);
            if (!runtimeRefreshPolicyLoaded ||
                runtimeRefreshFreshShips != ships.Length ||
                runtimeRefreshTimestampedShips != ships.Length ||
                runtimeRefreshReadOnlyShips != ships.Length)
            {
                failures.Add("Runtime telemetry refresh policy/status is incomplete. policy=" + runtimeRefreshPolicyLoaded +
                             ", fresh=" + runtimeRefreshFreshShips +
                             ", timestamped=" + runtimeRefreshTimestampedShips +
                             ", readOnly=" + runtimeRefreshReadOnlyShips +
                             ", ships=" + ships.Length + ".");
            }

            var overwatchEventPanelShips = CountOverwatchEventPanelShips(ships);
            if (overwatchEventLog == null || !overwatchEventLog.HasEvents || overwatchEventPanelShips != ships.Length)
            {
                failures.Add("Expected Overwatch event bridge to load events and bind every node panel, found " + overwatchEventPanelShips + " of " + ships.Length + " event-backed ships.");
            }

            var overwatchFilteredPanelShips = CountFilteredOverwatchEventPanelShips(ships);
            if (overwatchFilteredPanelShips != ships.Length)
            {
                failures.Add("Expected every Overwatch-backed ship panel to expose a readable active filter, found " + overwatchFilteredPanelShips + " of " + ships.Length + ".");
            }

            var buildRecipeSummary = VerifyBuildRecipeValidation(buildRecipeValidation, failures);
            var buildRecipePreviewSummary = VerifyBuildRecipePreview(buildRecipePreview, buildRecipeSummary, failures);
            var buildRecipePromotionSummary = VerifyBuildRecipePromotionProtocol(
                buildRecipePromotion,
                buildRecipePreview,
                buildRecipeSummary,
                failures);
            var buildRecipePromotionDryRunSummary = VerifyBuildRecipePromotionDryRun(buildRecipePromotionDryRun, failures);
            var buildRecipeReviewSummary = VerifyBuildRecipeReviewConsole(buildRecipePreview, buildRecipeSummary, failures);
            var gameMatchLayerSummary = VerifyGameMatchLayer(gameMatchLayer, failures);
            var playableMatchLoopSummary = VerifyPlayableMatchLoopV3(playableMatchLoop, failures);
            var crewDutySummary = VerifyCrewDutyReplay(crewDutyReplay, ships, failures);

            if (!gravityBoundary.HasOrbitCenter || !gravityBoundary.IsArtificialGravityEnabled)
            {
                failures.Add("Gravity boundary is not configured with an orbit center and artificial gravity.");
            }

            NodeShipView telemetryShip = null;
            for (var i = 0; i < ships.Length; i++)
            {
                if (string.Equals(ships[i]?.Node?.id, "hapa-telemetry-node", StringComparison.OrdinalIgnoreCase))
                {
                    telemetryShip = ships[i];
                    break;
                }
            }

            if (telemetryShip == null)
            {
                failures.Add("Telemetry ship not found; command route cannot be verified.");
                return Json(
                    failures,
                    "\"spawnedShips\":" + ships.Length +
                    ",\"nodeTelemetrySurfaces\":" + nodeTelemetryCount +
                    ",\"nodeControlSockets\":" + nodeSockets.Length);
            }

            var telemetrySurface = telemetryShip.GetComponent<HapaNodeControlTelemetry>();
            if (telemetryShip.RuntimeState?.liveState == null ||
                !string.Equals(telemetryShip.RuntimeState.liveState.truthStatus, "live_observation", StringComparison.OrdinalIgnoreCase))
            {
                failures.Add("Telemetry ship did not load a live_observation runtime state.");
            }

            var telemetryRealLocalRoomPanels = telemetrySurface == null ? 0 : telemetrySurface.RealLocalRoomPanelCount;
            if (telemetryRealLocalRoomPanels < 1)
            {
                failures.Add("Telemetry ship did not expose a real local room panel backing.");
            }

            var telemetryOverwatchFilterMatched = VerifyTelemetryOverwatchFilter(telemetrySurface, failures);

            router.RefreshShipsFromScene();
            router.SelectShip(telemetryShip);
            var nodeCardStatProfileReadable = panel != null && panel.HasReadableStatProfileDetail;
            if (!nodeCardStatProfileReadable)
            {
                failures.Add("NodeCardPanel did not expose readable stat profile detail for the selected telemetry ship.");
            }

            router.PlaySelectedNodeDutyCard();
            var readOnlyNodeDutyResolved = telemetrySurface != null && telemetrySurface.LastCommandUsedReadOnlyDuty;
            if (telemetrySurface == null || string.IsNullOrWhiteSpace(telemetrySurface.LastCommandSummary) || telemetrySurface.LastCommandSummary == "standby")
            {
                failures.Add("Selected node duty command did not update the telemetry node control surface.");
            }
            else if (!readOnlyNodeDutyResolved)
            {
                failures.Add("Selected node duty command did not resolve to a read-only runtime duty result.");
            }

            var safeDutyAccepted = false;
            socket.SafeCardAccepted += _ => safeDutyAccepted = true;
            router.PlayDefaultSafeDutyCard();
            if (!safeDutyAccepted)
            {
                failures.Add("PlayDefaultSafeDutyCard did not reach CardSocketController.");
            }

            var phoneBridgeAccepted = VerifyPhoneBridgeCommand(router, phoneBridge, failures);
            var webSocketBridgeAccepted = VerifyWebSocketBridgeCommand(router, webSocketBridge, failures);
            var overwatchFilterControlsAccepted = VerifyOverwatchFilterControls(router, telemetrySurface, failures);
            var phoneOverwatchFilterAccepted = VerifyPhoneOverwatchFilterCommand(router, phoneBridge, telemetrySurface, failures);
            var webSocketOverwatchFilterAccepted = VerifyWebSocketOverwatchFilterCommand(router, webSocketBridge, telemetrySurface, failures);

            if (!interiorNavigator.EnterShip(telemetryShip) || !gravityBoundary.IsInsideInterior)
            {
                failures.Add("Interior navigator did not enter telemetry ship or gravity boundary did not observe interior state.");
            }

            interiorNavigator.ExitInterior();
            router.Cancel();

            return Json(
                failures,
                "\"spawnedShips\":" + ships.Length +
                BuildCanonJson(canon) +
                ",\"nodeTelemetrySurfaces\":" + nodeTelemetryCount +
                ",\"statProfileShips\":" + statProfileShips +
                ",\"statProfileFocusStatShips\":" + statProfileFocusStatShips +
                ",\"statProfileProvenanceShips\":" + statProfileProvenanceShips +
                ",\"nodeCardStatProfileReadable\":" + (nodeCardStatProfileReadable ? "true" : "false") +
                ",\"roomPanelBackedShips\":" + roomPanelBackedShips +
                ",\"roomPanelSurfaces\":" + roomPanelSurfaces +
                ",\"realLocalRoomPanels\":" + realLocalRoomPanels +
                ",\"openableRoomPanels\":" + openableRoomPanels +
                ",\"operationalRoomPanelGroupShips\":" + operationalRoomPanelGroupShips +
                ",\"roomPanelProvenanceSurfaces\":" + roomPanelProvenanceSurfaces +
                ",\"roomWayfindingMarkers\":" + roomWayfindingMarkers +
                ",\"roomWayfindingPresetBackedMarkers\":" + roomWayfindingPresetBackedMarkers +
                ",\"roomWayfindingGroupContextMarkers\":" + roomWayfindingGroupContextMarkers +
                ",\"roomWayfindingGroupShips\":" + roomWayfindingGroupShips +
                ",\"telemetryRealLocalRoomPanels\":" + telemetryRealLocalRoomPanels +
                ",\"runtimeStateShips\":" + runtimeStateShips +
                ",\"runtimeRefreshPolicyLoaded\":" + (runtimeRefreshPolicyLoaded ? "true" : "false") +
                ",\"runtimeRefreshFreshShips\":" + runtimeRefreshFreshShips +
                ",\"runtimeRefreshTimestampedShips\":" + runtimeRefreshTimestampedShips +
                ",\"runtimeRefreshReadOnlyShips\":" + runtimeRefreshReadOnlyShips +
                ",\"overwatchEventsLoaded\":" + (overwatchEventLog?.CurrentLog?.events?.Length ?? 0) +
                ",\"overwatchEventPanelShips\":" + overwatchEventPanelShips +
                ",\"overwatchFilteredPanelShips\":" + overwatchFilteredPanelShips +
                ",\"telemetryOverwatchFilterMatched\":" + (telemetryOverwatchFilterMatched ? "true" : "false") +
                BuildBuildRecipeJson(buildRecipeSummary) +
                BuildBuildRecipePreviewJson(buildRecipePreviewSummary) +
                BuildBuildRecipePromotionJson(buildRecipePromotionSummary) +
                BuildBuildRecipePromotionDryRunJson(buildRecipePromotionDryRunSummary) +
                BuildBuildRecipeReviewJson(buildRecipeReviewSummary) +
                BuildGameMatchLayerJson(gameMatchLayerSummary) +
                BuildPlayableMatchLoopV3Json(playableMatchLoopSummary) +
                BuildCrewDutyReplayJson(crewDutySummary) +
                ",\"nodeControlSockets\":" + nodeSockets.Length +
                ",\"readOnlyNodeDutyResolved\":" + (readOnlyNodeDutyResolved ? "true" : "false") +
                ",\"safeDutyAccepted\":" + (safeDutyAccepted ? "true" : "false") +
                ",\"phoneBridgeAccepted\":" + (phoneBridgeAccepted ? "true" : "false") +
                ",\"webSocketBridgeAccepted\":" + (webSocketBridgeAccepted ? "true" : "false") +
                ",\"overwatchFilterControlsAccepted\":" + (overwatchFilterControlsAccepted ? "true" : "false") +
                ",\"phoneOverwatchFilterAccepted\":" + (phoneOverwatchFilterAccepted ? "true" : "false") +
                ",\"webSocketOverwatchFilterAccepted\":" + (webSocketOverwatchFilterAccepted ? "true" : "false") +
                ",\"boundaryRadius\":" + (gravityBoundary == null ? "0" : gravityBoundary.FleetBoundaryRadius.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)));
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(ActiveKey, false))
            {
                return;
            }

            if (!EditorApplication.isPlaying)
            {
                return;
            }

            var startedAt = SessionState.GetFloat(StartedAtKey, (float)EditorApplication.timeSinceStartup);
            if (EditorApplication.timeSinceStartup - startedAt < 2f)
            {
                return;
            }

            if (playCheckComplete)
            {
                return;
            }

            playCheckComplete = true;
            var playSummary = VerifyPlayMode();
            var editSummary = SessionState.GetString(EditSummaryKey, "{}");
            var report = "{\n" +
                         "  \"editMode\": " + editSummary + ",\n" +
                         "  \"playMode\": " + playSummary + "\n" +
                         "}\n";
            File.WriteAllText(ReportPath, report);
            SessionState.SetBool(ActiveKey, false);

            if (!playSummary.Contains("\"failures\":[]", StringComparison.Ordinal))
            {
                exitCode = 1;
            }

            EditorApplication.ExitPlaymode();
            EditorApplication.delayCall += () => EditorApplication.Exit(exitCode);
        }

        private static void ClearStaleBatchSession()
        {
            if (!SessionState.GetBool(ActiveKey, false))
            {
                return;
            }

            var startedAt = SessionState.GetFloat(StartedAtKey, -1f);
            var elapsed = (float)EditorApplication.timeSinceStartup - startedAt;
            if (startedAt < 0f || elapsed < -5f || elapsed > 180f)
            {
                SessionState.SetBool(ActiveKey, false);
                playCheckComplete = false;
                exitCode = 0;
                Debug.Log("Cleared stale Hapa Black Horizon batch verifier session flag.");
            }
        }

        private static string VerifyEditScene()
        {
            var failures = new List<string>();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            RequireObject<FleetBootstrap>("BH_Runtime_FleetBootstrap", failures);
            RequireObject<ShipSelectionController>("BH_MainCamera_ShipSelectionController", failures);
            RequireObject<RepoStateHud>("BH_Runtime_FleetBootstrap", failures);
            RequireObject<HapaInputRouter>("BH_Green_InteractionLayer/BH_Green_HapaInputRouter", failures);
            RequireObject<ShipFocusCamera>("BH_Green_InteractionLayer/BH_Green_ShipFocusCamera", failures);
            RequireObject<NodeCardPanel>("BH_Green_InteractionLayer/BH_Green_NodeCardPanel", failures);
            RequireObject<TelemetryPatrolDemo>("BH_Green_InteractionLayer/BH_Green_TelemetryPatrolDemo", failures);
            RequireObject<CardSocketController>("BH_Green_InteractionLayer/BH_Green_TelemetryPatrolDemo/BH_Green_CardSocketController", failures);

            CountMissingScripts(failures);
            VerifyManifestSearchOrder(failures);
            VerifySerializedReference<FleetBootstrap>("BH_Runtime_FleetBootstrap", "inputRouter", failures);
            VerifySerializedReference<HapaInputRouter>("BH_Green_InteractionLayer/BH_Green_HapaInputRouter", "raycastCamera", failures);
            VerifySerializedReference<HapaInputRouter>("BH_Green_InteractionLayer/BH_Green_HapaInputRouter", "selectionController", failures);
            VerifySerializedReference<HapaInputRouter>("BH_Green_InteractionLayer/BH_Green_HapaInputRouter", "repoStateHud", failures);
            VerifySerializedReference<HapaInputRouter>("BH_Green_InteractionLayer/BH_Green_HapaInputRouter", "nodeCardPanel", failures);
            VerifySerializedReference<HapaInputRouter>("BH_Green_InteractionLayer/BH_Green_HapaInputRouter", "focusCamera", failures);
            VerifySerializedReference<ShipFocusCamera>("BH_Green_InteractionLayer/BH_Green_ShipFocusCamera", "controlledCamera", failures);
            VerifySerializedReference<ShipFocusCamera>("BH_Green_InteractionLayer/BH_Green_ShipFocusCamera", "inputRouter", failures);
            VerifySerializedReference<CardSocketController>("BH_Green_InteractionLayer/BH_Green_TelemetryPatrolDemo/BH_Green_CardSocketController", "inputRouter", failures);
            VerifySerializedReference<TelemetryPatrolDemo>("BH_Green_InteractionLayer/BH_Green_TelemetryPatrolDemo", "cardSocket", failures);
            VerifySerializedReference<TelemetryPatrolDemo>("BH_Green_InteractionLayer/BH_Green_TelemetryPatrolDemo", "sweepOrigin", failures);
            VerifyStartupCameraComposition(failures);
            VerifyDemoHudLayout(failures);

            return Json(failures, "\"scene\":\"" + ScenePath + "\"");
        }

        private static string VerifyPlayMode()
        {
            var failures = new List<string>();
            var ships = UnityEngine.Object.FindObjectsByType<NodeShipView>(FindObjectsInactive.Exclude);
            if (ships.Length != 10)
            {
                failures.Add("Expected 10 spawned NodeShipView ships, found " + ships.Length + ".");
            }

            var shipIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            NodeShipView telemetryShip = null;
            foreach (var ship in ships)
            {
                if (ship.Node == null)
                {
                    failures.Add(ship.name + " has no manifest node.");
                    continue;
                }

                shipIds.Add(ship.Node.id);
                if (string.Equals(ship.Node.id, "hapa-telemetry-node", StringComparison.OrdinalIgnoreCase))
                {
                    telemetryShip = ship;
                }
            }

            if (!shipIds.Contains("hapa-dev-proto") || !shipIds.Contains("hapa-telemetry-node") || shipIds.Contains("hapa-space"))
            {
                failures.Add("Spawned ship ids do not match Blue generated manifest expectations.");
            }

            var visibility = VerifyStartupFleetVisibility(ships, failures);
            var router = UnityEngine.Object.FindAnyObjectByType<HapaInputRouter>();
            var phoneBridge = UnityEngine.Object.FindAnyObjectByType<HapaPhoneDeckBridge>();
            var webSocketBridge = UnityEngine.Object.FindAnyObjectByType<HapaWebSocketCommandBridge>();
            var focusCamera = UnityEngine.Object.FindAnyObjectByType<ShipFocusCamera>();
            var panel = UnityEngine.Object.FindAnyObjectByType<NodeCardPanel>();
            var socket = UnityEngine.Object.FindAnyObjectByType<CardSocketController>();
            var demo = UnityEngine.Object.FindAnyObjectByType<TelemetryPatrolDemo>();
            var interiorNavigator = UnityEngine.Object.FindAnyObjectByType<HapaShipInteriorNavigator>();
            var gravityBoundary = UnityEngine.Object.FindAnyObjectByType<HapaGravityBoundaryController>();
            var overwatchEventLog = UnityEngine.Object.FindAnyObjectByType<OverwatchEventLogLoader>();
            var buildRecipeValidation = UnityEngine.Object.FindAnyObjectByType<BuildRecipeValidationLoader>();
            var buildRecipePromotion = UnityEngine.Object.FindAnyObjectByType<BuildRecipePromotionProtocolLoader>();
            var buildRecipePromotionDryRun = UnityEngine.Object.FindAnyObjectByType<BuildRecipePromotionDryRunLoader>();
            var buildRecipePreview = UnityEngine.Object.FindAnyObjectByType<BuildRecipePreviewAssembler>();
            var gameMatchLayer = UnityEngine.Object.FindAnyObjectByType<GameMatchLayerLoader>();
            var playableMatchLoop = UnityEngine.Object.FindAnyObjectByType<PlayableMatchLoopV3Controller>();
            var crewDutyReplay = UnityEngine.Object.FindAnyObjectByType<CrewDutyReplayLoader>();
            var runtimeStateLoader = UnityEngine.Object.FindAnyObjectByType<NodeRuntimeStateLoader>();
            var docsViewer = UnityEngine.Object.FindAnyObjectByType<HapaDocsViewerHud>();
            var demoPolish = UnityEngine.Object.FindAnyObjectByType<HapaDemoScenePolishController>();
            var canon = VerifyCanonSceneAlpha(failures);

            if (router == null || phoneBridge == null || webSocketBridge == null || focusCamera == null || panel == null || socket == null || demo == null || interiorNavigator == null || gravityBoundary == null)
            {
                failures.Add("One or more Green interaction, phone/WebSocket bridge, interior navigation, or boundary/gravity components are missing in Play Mode.");
                return Json(failures, "\"spawnedShips\":" + ships.Length + BuildCanonJson(canon) + BuildVisibilityJson(visibility));
            }

            if (telemetryShip == null)
            {
                failures.Add("Telemetry ship not found; safe duty command target cannot be verified.");
                return Json(failures, "\"spawnedShips\":" + ships.Length + BuildCanonJson(canon) + BuildVisibilityJson(visibility));
            }

            router.RefreshShipsFromScene();
            router.SelectShip(telemetryShip);
            if (router.SelectedShip != telemetryShip)
            {
                failures.Add("SelectShip did not select hapa-telemetry-node through HapaInputRouter.");
            }

            var selectedBeforeCycle = router.SelectedShip;
            router.CycleShip(1);
            if (router.SelectedShip == null || router.SelectedShip == selectedBeforeCycle)
            {
                failures.Add("CycleShip did not advance selection through HapaInputRouter.");
            }

            router.SelectShip(telemetryShip);
            router.FocusSelectedShip();
            if (GetPrivateField<NodeShipView>(focusCamera, "targetShip") != telemetryShip)
            {
                failures.Add("FocusSelectedShip did not hand the selected ship to ShipFocusCamera.");
            }

            var focusReadable = VerifyFocusedShipReadable(focusCamera, telemetryShip, "FocusSelectedShip", failures);
            var focusedWorldLabels = CountActiveShipTextMeshes(ships);
            if (focusedWorldLabels > 0)
            {
                failures.Add("FocusSelectedShip left " + focusedWorldLabels + " active ship world labels/text meshes in the focused camera route.");
            }

            router.Recenter();
            if (GetPrivateField<NodeShipView>(focusCamera, "targetShip") != telemetryShip)
            {
                failures.Add("Recenter did not retain selected focus target.");
            }

            var recenterReadable = VerifyFocusedShipReadable(focusCamera, telemetryShip, "Recenter", failures);
            var recenterWorldLabels = CountActiveShipTextMeshes(ships);
            if (recenterWorldLabels > 0)
            {
                failures.Add("Recenter left " + recenterWorldLabels + " active ship world labels/text meshes in the focused camera route.");
            }

            var safeDutyAccepted = false;
            socket.SafeCardAccepted += _ => safeDutyAccepted = true;
            router.PlayDefaultSafeDutyCard();
            if (!safeDutyAccepted)
            {
                failures.Add("PlayDefaultSafeDutyCard did not reach CardSocketController.");
            }

            if (GetPrivateField<Coroutine>(demo, "activeSweep") == null)
            {
                failures.Add("TelemetryPatrolDemo did not start a sweep coroutine after safe duty command.");
            }

            var phoneBridgeAccepted = VerifyPhoneBridgeCommand(router, phoneBridge, failures);
            var webSocketBridgeAccepted = VerifyWebSocketBridgeCommand(router, webSocketBridge, failures);

            var nodeTelemetryCount = CountNodeTelemetrySurfaces(ships);
            if (nodeTelemetryCount != ships.Length)
            {
                failures.Add("Expected every spawned Hapa ship to expose node control telemetry, found " + nodeTelemetryCount + " of " + ships.Length + ".");
            }

            var statProfileShips = CountStatProfileShips(ships);
            var statProfileFocusStatShips = CountStatProfileFocusStatShips(ships);
            var statProfileProvenanceShips = CountStatProfileProvenanceShips(ships);
            var nodeCardStatProfileReadable = panel.HasReadableStatProfileDetail;
            if (statProfileShips != ships.Length ||
                statProfileFocusStatShips != ships.Length ||
                statProfileProvenanceShips != ships.Length ||
                !nodeCardStatProfileReadable)
            {
                failures.Add("Expected every spawned Hapa ship and the selected node card to expose designer-readable stat profile detail. profiles=" +
                             statProfileShips +
                             ", focus=" + statProfileFocusStatShips +
                             ", provenance=" + statProfileProvenanceShips +
                             ", cardReadable=" + nodeCardStatProfileReadable +
                             ", ships=" + ships.Length + ".");
            }

            var roomPanelBackedShips = CountRoomPanelBackedShips(ships);
            if (roomPanelBackedShips != ships.Length)
            {
                failures.Add("Expected every spawned Hapa ship to bind room panel presets, found " + roomPanelBackedShips + " of " + ships.Length + ".");
            }

            var roomPanelSurfaces = CountRoomPanelSurfaces(ships);
            var realLocalRoomPanels = CountRealLocalRoomPanels(ships);
            var openableRoomPanels = CountOpenableRoomPanels(ships);
            var operationalRoomPanelGroupShips = CountOperationalRoomPanelGroupShips(ships);
            var roomPanelProvenanceSurfaces = CountRoomPanelProvenanceSurfaces(ships);
            var roomWayfindingMarkers = CountRoomWayfindingMarkers(ships);
            var roomWayfindingPresetBackedMarkers = CountRoomWayfindingPresetBackedMarkers(ships);
            var roomWayfindingGroupContextMarkers = CountRoomWayfindingGroupContextMarkers(ships);
            var roomWayfindingGroupShips = CountRoomWayfindingGroupShips(ships);
            if (roomPanelSurfaces < 1 || realLocalRoomPanels < 1 || openableRoomPanels < 1)
            {
                failures.Add("Expected at least one displayed/openable real local room panel surface.");
            }
            if (operationalRoomPanelGroupShips < 2 || roomPanelProvenanceSurfaces < roomPanelSurfaces)
            {
                failures.Add("Expected dev and telemetry room panels to expose grouped, provenance-labeled operations. groupedShips=" +
                             operationalRoomPanelGroupShips + ", provenance=" + roomPanelProvenanceSurfaces + ", surfaces=" + roomPanelSurfaces + ".");
            }
            if (roomWayfindingMarkers < ships.Length * 3 ||
                roomWayfindingPresetBackedMarkers < roomWayfindingMarkers ||
                roomWayfindingGroupContextMarkers < roomWayfindingMarkers ||
                roomWayfindingGroupShips < 2)
            {
                failures.Add("Expected runtime room wayfinding markers with preset/group context. markers=" +
                             roomWayfindingMarkers +
                             ", presetBacked=" + roomWayfindingPresetBackedMarkers +
                             ", groupContext=" + roomWayfindingGroupContextMarkers +
                             ", groupShips=" + roomWayfindingGroupShips + ".");
            }

            var runtimeStateShips = CountRuntimeStateShips(ships);
            if (runtimeStateShips < 2)
            {
                failures.Add("Expected runtime state to load for at least dev-proto and telemetry node, found " + runtimeStateShips + " runtime-backed ships.");
            }

            var runtimeRefreshPolicyLoaded = HasRuntimeRefreshPolicy(runtimeStateLoader);
            var runtimeRefreshFreshShips = CountRuntimeRefreshFreshShips(ships);
            var runtimeRefreshTimestampedShips = CountRuntimeRefreshTimestampedShips(ships);
            var runtimeRefreshReadOnlyShips = CountRuntimeRefreshReadOnlyShips(ships);
            if (!runtimeRefreshPolicyLoaded ||
                runtimeRefreshFreshShips != ships.Length ||
                runtimeRefreshTimestampedShips != ships.Length ||
                runtimeRefreshReadOnlyShips != ships.Length)
            {
                failures.Add("Runtime telemetry refresh policy/status is incomplete. policy=" + runtimeRefreshPolicyLoaded +
                             ", fresh=" + runtimeRefreshFreshShips +
                             ", timestamped=" + runtimeRefreshTimestampedShips +
                             ", readOnly=" + runtimeRefreshReadOnlyShips +
                             ", ships=" + ships.Length + ".");
            }

            var overwatchEventPanelShips = CountOverwatchEventPanelShips(ships);
            if (overwatchEventLog == null || !overwatchEventLog.HasEvents || overwatchEventPanelShips != ships.Length)
            {
                failures.Add("Expected Overwatch event bridge to load events and bind every node panel, found " + overwatchEventPanelShips + " of " + ships.Length + " event-backed ships.");
            }

            var overwatchFilteredPanelShips = CountFilteredOverwatchEventPanelShips(ships);
            if (overwatchFilteredPanelShips != ships.Length)
            {
                failures.Add("Expected every Overwatch-backed ship panel to expose a readable active filter, found " + overwatchFilteredPanelShips + " of " + ships.Length + ".");
            }

            var buildRecipeSummary = VerifyBuildRecipeValidation(buildRecipeValidation, failures);
            var buildRecipePreviewSummary = VerifyBuildRecipePreview(buildRecipePreview, buildRecipeSummary, failures);
            var buildRecipePromotionSummary = VerifyBuildRecipePromotionProtocol(
                buildRecipePromotion,
                buildRecipePreview,
                buildRecipeSummary,
                failures);
            var buildRecipePromotionDryRunSummary = VerifyBuildRecipePromotionDryRun(buildRecipePromotionDryRun, failures);
            var buildRecipeReviewSummary = VerifyBuildRecipeReviewConsole(buildRecipePreview, buildRecipeSummary, failures);
            var gameMatchLayerSummary = VerifyGameMatchLayer(gameMatchLayer, failures);
            var playableMatchLoopSummary = VerifyPlayableMatchLoopV3(playableMatchLoop, failures);
            var crewDutySummary = VerifyCrewDutyReplay(crewDutyReplay, ships, failures);
            var docsViewerSummary = VerifyDocsViewer(docsViewer, failures);
            var demoPolishSummary = VerifyDemoScenePolish(demoPolish, failures);

            var telemetrySurface = telemetryShip.GetComponent<HapaNodeControlTelemetry>();
            if (telemetryShip.RuntimeState?.liveState == null ||
                !string.Equals(telemetryShip.RuntimeState.liveState.truthStatus, "live_observation", StringComparison.OrdinalIgnoreCase))
            {
                failures.Add("Telemetry ship runtime state is missing or not marked live_observation.");
            }

            var telemetryRealLocalRoomPanels = telemetrySurface == null ? 0 : telemetrySurface.RealLocalRoomPanelCount;
            if (telemetryRealLocalRoomPanels < 1)
            {
                failures.Add("Telemetry ship did not expose a real local room panel backing.");
            }

            var telemetryOverwatchFilterMatched = VerifyTelemetryOverwatchFilter(telemetrySurface, failures);
            var overwatchFilterControlsAccepted = VerifyOverwatchFilterControls(router, telemetrySurface, failures);
            var phoneOverwatchFilterAccepted = VerifyPhoneOverwatchFilterCommand(router, phoneBridge, telemetrySurface, failures);
            var webSocketOverwatchFilterAccepted = VerifyWebSocketOverwatchFilterCommand(router, webSocketBridge, telemetrySurface, failures);

            router.PlaySelectedNodeDutyCard();
            var readOnlyNodeDutyResolved = telemetrySurface != null && telemetrySurface.LastCommandUsedReadOnlyDuty;
            if (telemetrySurface == null || string.IsNullOrWhiteSpace(telemetrySurface.LastCommandSummary) || telemetrySurface.LastCommandSummary == "standby")
            {
                failures.Add("PlaySelectedNodeDutyCard did not update the selected node control telemetry surface.");
            }
            else if (!readOnlyNodeDutyResolved)
            {
                failures.Add("PlaySelectedNodeDutyCard did not resolve to a read-only runtime duty result.");
            }

            var walkableInteriorCount = 0;
            foreach (var ship in ships)
            {
                if (ship != null && ship.HasWalkableInterior)
                {
                    walkableInteriorCount++;
                }
            }

            if (walkableInteriorCount != ships.Length)
            {
                failures.Add("Expected every spawned Hapa ship to expose a walkable interior scaffold, found " + walkableInteriorCount + " of " + ships.Length + ".");
            }

            var enteredInterior = interiorNavigator.EnterShip(telemetryShip) && interiorNavigator.IsInsideInterior;
            var interiorReadabilityLightsActive = enteredInterior && interiorNavigator.InteriorReadabilityLightsActive;
            if (!enteredInterior)
            {
                failures.Add("HapaShipInteriorNavigator could not enter the telemetry ship interior.");
            }
            else if (!interiorReadabilityLightsActive)
            {
                failures.Add("HapaShipInteriorNavigator entered the telemetry ship but did not enable interior readability lights.");
            }

            if (!gravityBoundary.IsArtificialGravityEnabled || !gravityBoundary.HasOrbitCenter)
            {
                failures.Add("HapaGravityBoundaryController is not configured with artificial gravity and an orbit center.");
            }

            interiorNavigator.ExitInterior();

            router.Cancel();
            if (GetPrivateField<NodeShipView>(focusCamera, "targetShip") != null)
            {
                failures.Add("Cancel did not clear ShipFocusCamera target.");
            }

            if (GetPrivateField<bool>(panel, "visible"))
            {
                failures.Add("Cancel did not hide NodeCardPanel.");
            }

            return Json(
                failures,
                "\"spawnedShips\":" + ships.Length +
                BuildCanonJson(canon) +
                BuildVisibilityJson(visibility) +
                ",\"safeDutyAccepted\":" + (safeDutyAccepted ? "true" : "false") +
                ",\"walkableInteriors\":" + CountWalkableInteriors(ships) +
                ",\"nodeTelemetrySurfaces\":" + nodeTelemetryCount +
                ",\"statProfileShips\":" + statProfileShips +
                ",\"statProfileFocusStatShips\":" + statProfileFocusStatShips +
                ",\"statProfileProvenanceShips\":" + statProfileProvenanceShips +
                ",\"nodeCardStatProfileReadable\":" + (nodeCardStatProfileReadable ? "true" : "false") +
                ",\"roomPanelBackedShips\":" + roomPanelBackedShips +
                ",\"roomPanelSurfaces\":" + roomPanelSurfaces +
                ",\"realLocalRoomPanels\":" + realLocalRoomPanels +
                ",\"openableRoomPanels\":" + openableRoomPanels +
                ",\"operationalRoomPanelGroupShips\":" + operationalRoomPanelGroupShips +
                ",\"roomPanelProvenanceSurfaces\":" + roomPanelProvenanceSurfaces +
                ",\"roomWayfindingMarkers\":" + roomWayfindingMarkers +
                ",\"roomWayfindingPresetBackedMarkers\":" + roomWayfindingPresetBackedMarkers +
                ",\"roomWayfindingGroupContextMarkers\":" + roomWayfindingGroupContextMarkers +
                ",\"roomWayfindingGroupShips\":" + roomWayfindingGroupShips +
                ",\"telemetryRealLocalRoomPanels\":" + telemetryRealLocalRoomPanels +
                ",\"runtimeStateShips\":" + runtimeStateShips +
                ",\"runtimeRefreshPolicyLoaded\":" + (runtimeRefreshPolicyLoaded ? "true" : "false") +
                ",\"runtimeRefreshFreshShips\":" + runtimeRefreshFreshShips +
                ",\"runtimeRefreshTimestampedShips\":" + runtimeRefreshTimestampedShips +
                ",\"runtimeRefreshReadOnlyShips\":" + runtimeRefreshReadOnlyShips +
                ",\"overwatchEventsLoaded\":" + (overwatchEventLog?.CurrentLog?.events?.Length ?? 0) +
                ",\"overwatchEventPanelShips\":" + overwatchEventPanelShips +
                ",\"overwatchFilteredPanelShips\":" + overwatchFilteredPanelShips +
                ",\"telemetryOverwatchFilterMatched\":" + (telemetryOverwatchFilterMatched ? "true" : "false") +
                BuildBuildRecipeJson(buildRecipeSummary) +
                BuildBuildRecipePreviewJson(buildRecipePreviewSummary) +
                BuildBuildRecipePromotionJson(buildRecipePromotionSummary) +
                BuildBuildRecipePromotionDryRunJson(buildRecipePromotionDryRunSummary) +
                BuildBuildRecipeReviewJson(buildRecipeReviewSummary) +
                BuildGameMatchLayerJson(gameMatchLayerSummary) +
                BuildPlayableMatchLoopV3Json(playableMatchLoopSummary) +
                BuildCrewDutyReplayJson(crewDutySummary) +
                BuildDocsViewerJson(docsViewerSummary) +
                BuildDemoScenePolishJson(demoPolishSummary) +
                ",\"readOnlyNodeDutyResolved\":" + (readOnlyNodeDutyResolved ? "true" : "false") +
                ",\"phoneBridgeAccepted\":" + (phoneBridgeAccepted ? "true" : "false") +
                ",\"webSocketBridgeAccepted\":" + (webSocketBridgeAccepted ? "true" : "false") +
                ",\"overwatchFilterControlsAccepted\":" + (overwatchFilterControlsAccepted ? "true" : "false") +
                ",\"phoneOverwatchFilterAccepted\":" + (phoneOverwatchFilterAccepted ? "true" : "false") +
                ",\"webSocketOverwatchFilterAccepted\":" + (webSocketOverwatchFilterAccepted ? "true" : "false") +
                ",\"boundaryRadius\":" + gravityBoundary.FleetBoundaryRadius.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) +
                ",\"focusReadable\":" + (focusReadable ? "true" : "false") +
                ",\"recenterReadable\":" + (recenterReadable ? "true" : "false") +
                ",\"focusedWorldLabels\":" + focusedWorldLabels +
                ",\"recenterWorldLabels\":" + recenterWorldLabels +
                ",\"interiorReadabilityLightsActive\":" + (interiorReadabilityLightsActive ? "true" : "false"));
        }

        private static T RequireObject<T>(string path, List<string> failures) where T : Component
        {
            var target = GameObject.Find(path);
            if (target == null)
            {
                failures.Add("Missing scene object: " + path);
                return null;
            }

            var component = target.GetComponent<T>();
            if (component == null)
            {
                failures.Add("Missing " + typeof(T).Name + " on " + path);
            }

            return component;
        }

        private static void CountMissingScripts(List<string> failures)
        {
            var missingCount = 0;
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                {
                    var components = transform.GetComponents<Component>();
                    foreach (var component in components)
                    {
                        if (component == null)
                        {
                            missingCount++;
                        }
                    }
                }
            }

            if (missingCount > 0)
            {
                failures.Add("Scene has " + missingCount + " missing script component(s).");
            }
        }

        private static void VerifyManifestSearchOrder(List<string> failures)
        {
            var loader = RequireObject<FleetManifestLoader>("BH_Runtime_FleetBootstrap", failures);
            if (loader == null)
            {
                return;
            }

            var serializedObject = new SerializedObject(loader);
            var paths = serializedObject.FindProperty("manifestSearchPaths");
            if (paths == null || paths.arraySize < 2)
            {
                failures.Add("FleetManifestLoader manifestSearchPaths is not configured.");
                return;
            }

            var first = paths.GetArrayElementAtIndex(0).stringValue;
            if (first != "Assets/HapaBlackHorizon/Data/Generated/fleet_manifest.json")
            {
                failures.Add("FleetManifestLoader does not prefer Blue generated manifest first.");
            }
        }

        private static void VerifyStartupCameraComposition(List<string> failures)
        {
            var camera = Camera.main != null ? Camera.main : UnityEngine.Object.FindAnyObjectByType<Camera>();
            if (camera == null)
            {
                failures.Add("No startup camera found for fleet composition.");
                return;
            }

            var position = camera.transform.position;
            var pitch = NormalizePitch(camera.transform.rotation.eulerAngles.x);
            if (position.y < 32f || position.z > -90f)
            {
                failures.Add("Startup camera is not pulled back/high enough for the full fleet read.");
            }

            if (pitch < 16f || pitch > 32f)
            {
                failures.Add("Startup camera pitch should stay between 16 and 32 degrees for fleet readability.");
            }

            if (camera.fieldOfView < 52f || camera.fieldOfView > 66f)
            {
                failures.Add("Startup camera field of view should stay near the demo-readable range.");
            }

            if (camera.farClipPlane < 180f)
            {
                failures.Add("Startup camera far clip is too short for outer orbit lanes.");
            }
        }

        private static void VerifyDemoHudLayout(List<string> failures)
        {
            var panel = RequireObject<NodeCardPanel>("BH_Green_InteractionLayer/BH_Green_NodeCardPanel", failures);
            if (panel == null)
            {
                return;
            }

            var serializedObject = new SerializedObject(panel);
            var visible = serializedObject.FindProperty("visible");
            if (visible != null && visible.boolValue)
            {
                failures.Add("NodeCardPanel should start hidden so the opening fleet composition is unobscured.");
            }

            var panelRect = serializedObject.FindProperty("panelRect");
            if (panelRect != null)
            {
                var rect = panelRect.rectValue;
                if (rect.width > 400f || rect.height > 480f)
                {
                    failures.Add("NodeCardPanel serialized size is too large for demo-safe fleet visibility.");
                }
            }
        }

        private static FleetVisibilitySummary VerifyStartupFleetVisibility(NodeShipView[] ships, List<string> failures)
        {
            var camera = Camera.main != null ? Camera.main : UnityEngine.Object.FindAnyObjectByType<Camera>();
            if (camera == null)
            {
                failures.Add("No main camera found in Play Mode for startup fleet visibility.");
                return default;
            }

            var visibleCount = 0;
            var visibleLabelCount = 0;
            var clearOfDemoUiCount = 0;
            var viewportCenters = new List<Vector2>();
            foreach (var ship in ships)
            {
                if (ship == null)
                {
                    continue;
                }

                var representativePoint = RepresentativeShipPoint(ship);
                var viewport = camera.WorldToViewportPoint(representativePoint);
                if (viewport.z > 0f)
                {
                    viewportCenters.Add(new Vector2(viewport.x, viewport.y));
                }

                if (viewport.z > 0f && viewport.x >= 0.03f && viewport.x <= 0.97f && viewport.y >= 0.08f && viewport.y <= 0.94f)
                {
                    visibleCount++;

                    if (!IsInDemoUiGuardZone(viewport))
                    {
                        clearOfDemoUiCount++;
                    }
                }

                if (HasReadableLabel(camera, ship))
                {
                    visibleLabelCount++;
                }
            }

            var requiredVisible = Mathf.Min(8, ships.Length);
            if (visibleCount < requiredVisible)
            {
                failures.Add("Startup camera only frames " + visibleCount + " of " + ships.Length + " ships.");
            }

            var requiredLabels = Mathf.Min(7, ships.Length);
            if (visibleLabelCount < requiredLabels)
            {
                failures.Add("Startup camera only frames " + visibleLabelCount + " readable ship labels.");
            }

            var requiredUnobscured = Mathf.Min(8, ships.Length);
            if (clearOfDemoUiCount < requiredUnobscured)
            {
                failures.Add("Startup HUD/card guard zones leave only " + clearOfDemoUiCount + " ships unobscured.");
            }

            var closestPair = 1f;
            if (viewportCenters.Count > 1)
            {
                closestPair = float.PositiveInfinity;
                for (var i = 0; i < viewportCenters.Count; i++)
                {
                    for (var j = i + 1; j < viewportCenters.Count; j++)
                    {
                        closestPair = Mathf.Min(closestPair, Vector2.Distance(viewportCenters[i], viewportCenters[j]));
                    }
                }

                if (closestPair < 0.035f && visibleLabelCount < ships.Length)
                {
                    failures.Add("Startup ship targets are tightly clustered and not every label is readable for a smoke demo.");
                }
            }

            return new FleetVisibilitySummary
            {
                visibleShips = visibleCount,
                visibleLabels = visibleLabelCount,
                shipsClearOfDemoUi = clearOfDemoUiCount,
                closestViewportPair = closestPair
            };
        }

        private static void VerifySerializedReference<T>(string path, string fieldName, List<string> failures) where T : Component
        {
            var component = RequireObject<T>(path, failures);
            if (component == null)
            {
                return;
            }

            var serializedObject = new SerializedObject(component);
            var property = serializedObject.FindProperty(fieldName);
            if (property == null)
            {
                failures.Add("Missing serialized field " + fieldName + " on " + typeof(T).Name + ".");
                return;
            }

            if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null)
            {
                failures.Add(typeof(T).Name + "." + fieldName + " is not wired.");
            }
        }

        private static Bounds BuildBounds(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            var foundRenderer = false;
            var bounds = new Bounds(root.position, Vector3.one);
            foreach (var renderer in renderers)
            {
                if (renderer == null || renderer.GetComponent<TextMesh>() != null)
                {
                    continue;
                }

                if (!foundRenderer)
                {
                    bounds = renderer.bounds;
                    foundRenderer = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            if (foundRenderer)
            {
                return bounds;
            }

            var colliders = root.GetComponentsInChildren<Collider>();
            if (colliders.Length > 0)
            {
                bounds = colliders[0].bounds;
                for (var i = 1; i < colliders.Length; i++)
                {
                    bounds.Encapsulate(colliders[i].bounds);
                }

                return bounds;
            }

            return new Bounds(root.position, Vector3.one);
        }

        private static bool VerifyFocusedShipReadable(
            ShipFocusCamera focusCamera,
            NodeShipView ship,
            string commandName,
            List<string> failures)
        {
            var camera = Camera.main != null ? Camera.main : UnityEngine.Object.FindAnyObjectByType<Camera>();
            if (camera == null || focusCamera == null || ship == null)
            {
                failures.Add(commandName + " could not be visually verified because a camera, focus camera, or ship was missing.");
                return false;
            }

            InvokePrivate(focusCamera, "LateUpdate");

            var targetPoint = ship.FocusAnchor == null ? BuildBounds(ship.transform).center : ship.FocusAnchor.position;
            var viewport = camera.WorldToViewportPoint(targetPoint);
            var readable = viewport.z > 0f &&
                           viewport.x >= 0.18f && viewport.x <= 0.82f &&
                           viewport.y >= 0.18f && viewport.y <= 0.82f;
            if (!readable)
            {
                failures.Add(commandName + " did not leave the selected ship in a readable camera viewport.");
            }

            if (Vector3.Distance(camera.transform.position, targetPoint) < 6f)
            {
                failures.Add(commandName + " moved the camera too close to the selected ship.");
                readable = false;
            }

            return readable;
        }

        private static bool HasReadableLabel(Camera camera, NodeShipView ship)
        {
            var labels = ship.GetComponentsInChildren<TextMesh>();
            foreach (var label in labels)
            {
                if (label == null)
                {
                    continue;
                }

                var viewport = camera.WorldToViewportPoint(label.transform.position);
                if (viewport.z > 0f && viewport.x >= 0.02f && viewport.x <= 0.98f && viewport.y >= 0.04f && viewport.y <= 0.98f)
                {
                    return true;
                }
            }

            return false;
        }

        private static int CountActiveShipTextMeshes(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                if (ship == null)
                {
                    continue;
                }

                var labels = ship.GetComponentsInChildren<TextMesh>(false);
                count += labels.Length;
            }

            return count;
        }

        private static Vector3 RepresentativeShipPoint(NodeShipView ship)
        {
            if (ship == null)
            {
                return Vector3.zero;
            }

            if (ship.FocusAnchor != null)
            {
                return ship.FocusAnchor.position;
            }

            var labels = ship.GetComponentsInChildren<TextMesh>();
            foreach (var label in labels)
            {
                if (label != null)
                {
                    return label.transform.position;
                }
            }

            return BuildBounds(ship.transform).center;
        }

        private static bool IsInDemoUiGuardZone(Vector3 viewport)
        {
            var inLeftHud = viewport.x <= 0.32f && viewport.y >= 0.68f;
            var inRightNodeCard = viewport.x >= 0.68f && viewport.y >= 0.38f;
            return inLeftHud || inRightNodeCard;
        }

        private static void InvokePrivate(object target, string methodName)
        {
            var method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
            method?.Invoke(target, null);
        }

        private static float NormalizePitch(float angle)
        {
            return angle > 180f ? angle - 360f : angle;
        }

        private static T GetPrivateField<T>(object target, string fieldName)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return field == null ? default : (T)field.GetValue(target);
        }

        private static string BuildVisibilityJson(FleetVisibilitySummary visibility)
        {
            return ",\"visibleShips\":" + visibility.visibleShips +
                   ",\"visibleLabels\":" + visibility.visibleLabels +
                   ",\"shipsClearOfDemoUi\":" + visibility.shipsClearOfDemoUi +
                   ",\"closestViewportPair\":" + visibility.closestViewportPair.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static CanonSceneSummary VerifyCanonSceneAlpha(List<string> failures)
        {
            var summary = new CanonSceneSummary
            {
                blackHoles = CountObjectsWithPrefix("BH_CanonBlackHole_"),
                stations = CountObjectsWithPrefix("BH_CanonStation_"),
                hasArtifact = GameObject.Find("BH_CentralAlienArtifact_Contested") != null,
                hasArtifactLight = false,
                hasEpicClock = GameObject.Find("BH_EpicClock_OrbitProgress") != null,
                hasEpicClockData = false,
                epicClockProgress = 0f,
                tensionLines = CountObjectsWithPrefix("BH_ArtifactTension_"),
                stationOrbitArcs = CountObjectsWithPrefix("BH_CanonOrbitArc_"),
                clarityLabels = CountObjectsWithPrefix("BH_CanonLabel_"),
                clockTicks = CountObjectsWithPrefix("BH_EpicClockTick_"),
                hasClockNeedle = GameObject.Find("BH_EpicClockNeedle") != null,
                artifactClaimMarkers = CountObjectsWithPrefix("BH_ArtifactClaimMarker_")
            };

            var artifact = GameObject.Find("BH_CentralAlienArtifact_Contested");
            summary.hasArtifactLight = artifact != null && artifact.GetComponent<Light>() != null;
            var pulse = UnityEngine.Object.FindAnyObjectByType<HapaCanonScenePulse>();
            summary.hasEpicClockData = pulse != null && pulse.HasEpicClockData;
            summary.epicClockProgress = pulse == null ? 0f : pulse.DataProgressFraction;

            if (summary.blackHoles < 2)
            {
                failures.Add("Canon scene alpha expected two black-hole visuals, found " + summary.blackHoles + ".");
            }

            if (summary.stations < 2)
            {
                failures.Add("Canon scene alpha expected two station prototypes, found " + summary.stations + ".");
            }

            if (!summary.hasArtifact || !summary.hasArtifactLight)
            {
                failures.Add("Canon scene alpha central alien artifact is missing or lacks state lighting.");
            }

            if (!summary.hasEpicClock)
            {
                failures.Add("Canon scene alpha is missing the orbit/epic clock visual.");
            }

            if (!summary.hasEpicClockData || summary.epicClockProgress <= 0f)
            {
                failures.Add("Orbit epic clock is missing data-backed progress.");
            }

            if (summary.tensionLines < 2 || summary.stationOrbitArcs < 2)
            {
                failures.Add("Canon scene alpha is missing artifact tension lines or station orbit arcs.");
            }

            if (summary.clarityLabels < 5)
            {
                failures.Add("Canon scene alpha expected at least five canon clarity labels, found " + summary.clarityLabels + ".");
            }

            if (summary.clockTicks < 8 || !summary.hasClockNeedle)
            {
                failures.Add("Orbit epic clock needs readable tick marks and a live progress needle. ticks=" +
                             summary.clockTicks + ", needle=" + summary.hasClockNeedle + ".");
            }

            if (summary.artifactClaimMarkers < 2)
            {
                failures.Add("Canon scene alpha expected two artifact claim markers, found " + summary.artifactClaimMarkers + ".");
            }

            return summary;
        }

        private static int CountObjectsWithPrefix(string prefix)
        {
            var count = 0;
            foreach (var transform in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (transform != null && transform.name.StartsWith(prefix, StringComparison.Ordinal))
                {
                    count++;
                }
            }

            return count;
        }

        private static string BuildCanonJson(CanonSceneSummary canon)
        {
            return ",\"canonBlackHoles\":" + canon.blackHoles +
                   ",\"canonStations\":" + canon.stations +
                   ",\"canonArtifact\":" + (canon.hasArtifact ? "true" : "false") +
                   ",\"canonArtifactLight\":" + (canon.hasArtifactLight ? "true" : "false") +
                   ",\"canonEpicClock\":" + (canon.hasEpicClock ? "true" : "false") +
                   ",\"epicClockDataBacked\":" + (canon.hasEpicClockData ? "true" : "false") +
                   ",\"epicClockProgress\":" + canon.epicClockProgress.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture) +
                   ",\"canonTensionLines\":" + canon.tensionLines +
                   ",\"canonStationOrbitArcs\":" + canon.stationOrbitArcs +
                   ",\"canonClarityLabels\":" + canon.clarityLabels +
                   ",\"canonClockTicks\":" + canon.clockTicks +
                   ",\"canonClockNeedle\":" + (canon.hasClockNeedle ? "true" : "false") +
                   ",\"canonArtifactClaimMarkers\":" + canon.artifactClaimMarkers;
        }

        private static DocsViewerSmokeSummary VerifyDocsViewer(HapaDocsViewerHud docsViewer, List<string> failures)
        {
            var summary = new DocsViewerSmokeSummary
            {
                present = docsViewer != null,
                documentCount = 0,
                presentDocuments = 0,
                hasReadme = false,
                hasAgents = false,
                hasTesting = false,
                hasFeatureParity = false,
                rendersPrimaryDocs = false,
                sanitizesMarkdown = false,
                executesHtml = false,
                rawCopyAvailable = false,
                sourcePathVisible = false,
                primaryShellVisible = false,
                activeDocumentLabel = "none",
                activeDocumentSourcePath = string.Empty
            };

            if (docsViewer == null)
            {
                failures.Add("HapaDocsViewerHud is missing; Unity has no safe README/Docs/Protocol surface.");
                return summary;
            }

            docsViewer.RefreshDocuments();
            summary.documentCount = docsViewer.DocumentCount;
            summary.presentDocuments = docsViewer.PresentDocumentCount;
            summary.hasReadme = docsViewer.HasReadme;
            summary.hasAgents = docsViewer.HasAgents;
            summary.hasTesting = docsViewer.HasTesting;
            summary.hasFeatureParity = docsViewer.HasFeatureParity;
            summary.rendersPrimaryDocs = docsViewer.RendersPrimaryDocs;
            summary.sanitizesMarkdown = docsViewer.SanitizesMarkdown;
            summary.executesHtml = docsViewer.ExecutesHtml;
            summary.rawCopyAvailable = docsViewer.RawCopyAvailable;
            summary.sourcePathVisible = docsViewer.SourcePathVisible;
            summary.primaryShellVisible = docsViewer.IsPrimaryShellVisible;
            summary.activeDocumentLabel = docsViewer.ActiveDocumentLabel;
            summary.activeDocumentSourcePath = docsViewer.ActiveDocumentSourcePath;

            if (!summary.primaryShellVisible || !summary.rendersPrimaryDocs)
            {
                failures.Add("HapaDocsViewerHud must show a primary shell and load README, AGENTS, TESTING, and FEATURE_PARITY docs.");
            }

            if (summary.presentDocuments < 4 || !summary.hasReadme || !summary.hasAgents || !summary.hasTesting || !summary.hasFeatureParity)
            {
                failures.Add("HapaDocsViewerHud did not load all four required project documents.");
            }

            if (!summary.sanitizesMarkdown || summary.executesHtml)
            {
                failures.Add("HapaDocsViewerHud must sanitize markdown and never execute HTML/script content.");
            }

            if (!summary.rawCopyAvailable || !summary.sourcePathVisible)
            {
                failures.Add("HapaDocsViewerHud must expose copyable source paths for human inspection.");
            }

            return summary;
        }

        private static string BuildDocsViewerJson(DocsViewerSmokeSummary summary)
        {
            return ",\"docsViewerPresent\":" + (summary.present ? "true" : "false") +
                   ",\"docsViewerDocuments\":" + summary.documentCount +
                   ",\"docsViewerPresentDocuments\":" + summary.presentDocuments +
                   ",\"docsViewerHasReadme\":" + (summary.hasReadme ? "true" : "false") +
                   ",\"docsViewerHasAgents\":" + (summary.hasAgents ? "true" : "false") +
                   ",\"docsViewerHasTesting\":" + (summary.hasTesting ? "true" : "false") +
                   ",\"docsViewerHasFeatureParity\":" + (summary.hasFeatureParity ? "true" : "false") +
                   ",\"docsViewerRendersPrimaryDocs\":" + (summary.rendersPrimaryDocs ? "true" : "false") +
                   ",\"docsViewerSanitizesMarkdown\":" + (summary.sanitizesMarkdown ? "true" : "false") +
                   ",\"docsViewerExecutesHtml\":" + (summary.executesHtml ? "true" : "false") +
                   ",\"docsViewerRawCopyAvailable\":" + (summary.rawCopyAvailable ? "true" : "false") +
                   ",\"docsViewerSourcePathVisible\":" + (summary.sourcePathVisible ? "true" : "false") +
                   ",\"docsViewerPrimaryShellVisible\":" + (summary.primaryShellVisible ? "true" : "false") +
                   ",\"docsViewerActiveLabel\":\"" + EscapeJson(summary.activeDocumentLabel) + "\"" +
                   ",\"docsViewerActiveSource\":\"" + EscapeJson(summary.activeDocumentSourcePath) + "\"";
        }

        private static DemoScenePolishSmokeSummary VerifyDemoScenePolish(HapaDemoScenePolishController demoPolish, List<string> failures)
        {
            var summary = new DemoScenePolishSmokeSummary
            {
                present = demoPolish != null,
                applied = demoPolish != null && demoPolish.IsApplied,
                runtimeLights = demoPolish != null ? demoPolish.RuntimeLightCount : 0,
                routeMarkers = demoPolish != null ? demoPolish.RouteMarkerCount : 0,
                cameraWaypoints = demoPolish != null ? demoPolish.CameraWaypointCount : 0,
                statusAnchors = demoPolish != null ? demoPolish.StatusAnchorCount : 0,
                rcRouteOnly = demoPolish != null && demoPolish.RcRouteOnly
            };

            if (!summary.present || !summary.applied)
            {
                failures.Add("Phase 6 demo scene polish rig is missing or was not applied at runtime.");
                return summary;
            }

            if (summary.runtimeLights < 4)
            {
                failures.Add("Phase 6 demo polish expected at least four runtime readability lights, found " + summary.runtimeLights + ".");
            }

            if (summary.routeMarkers < 3 || summary.cameraWaypoints < 3 || summary.statusAnchors < 3)
            {
                failures.Add("Phase 6 demo polish expected three route markers, camera waypoints, and status anchors. markers=" +
                             summary.routeMarkers +
                             ", waypoints=" + summary.cameraWaypoints +
                             ", anchors=" + summary.statusAnchors + ".");
            }

            if (!summary.rcRouteOnly)
            {
                failures.Add("Phase 6 demo polish must stay limited to the RC route.");
            }

            return summary;
        }

        private static string BuildDemoScenePolishJson(DemoScenePolishSmokeSummary summary)
        {
            return ",\"demoPolishRigPresent\":" + (summary.present ? "true" : "false") +
                   ",\"demoPolishApplied\":" + (summary.applied ? "true" : "false") +
                   ",\"demoPolishRuntimeLights\":" + summary.runtimeLights +
                   ",\"demoPolishRouteMarkers\":" + summary.routeMarkers +
                   ",\"demoPolishCameraWaypoints\":" + summary.cameraWaypoints +
                   ",\"demoPolishStatusAnchors\":" + summary.statusAnchors +
                   ",\"demoPolishRcRouteOnly\":" + (summary.rcRouteOnly ? "true" : "false");
        }

        private static int CountWalkableInteriors(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                if (ship != null && ship.HasWalkableInterior)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountNodeTelemetrySurfaces(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null && telemetry.RoomPanelCount > 0 && telemetry.SocketCount > 0)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountStatProfileShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                if (HasReadableStatProfile(ship?.Node?.statProfile))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountStatProfileFocusStatShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                if (HasFiveFocusStats(ship?.Node?.statProfile?.focusStats))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountStatProfileProvenanceShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var provenance = ship?.Node?.statProfile?.provenance;
                if (provenance != null &&
                    provenance.Length >= 4 &&
                    !string.IsNullOrWhiteSpace(provenance[0]?.sourceId) &&
                    !string.IsNullOrWhiteSpace(provenance[0]?.classification))
                {
                    count++;
                }
            }

            return count;
        }

        private static bool HasReadableStatProfile(FleetStatProfile profile)
        {
            return profile != null &&
                   !string.IsNullOrWhiteSpace(profile.version) &&
                   !string.IsNullOrWhiteSpace(profile.roleProfile) &&
                   !string.IsNullOrWhiteSpace(profile.sourceSnapshotId) &&
                   profile.signals != null &&
                   profile.thresholds != null &&
                   HasFiveFocusStats(profile.focusStats) &&
                   profile.provenance != null &&
                   profile.provenance.Length > 0;
        }

        private static bool HasFiveFocusStats(FleetFocusStats focusStats)
        {
            return focusStats != null &&
                   HasFocusStat(focusStats.mass) &&
                   HasFocusStat(focusStats.energy) &&
                   HasFocusStat(focusStats.armor) &&
                   HasFocusStat(focusStats.crewCapacity) &&
                   HasFocusStat(focusStats.dutyPressure);
        }

        private static bool HasFocusStat(FleetFocusStat focusStat)
        {
            return focusStat != null &&
                   focusStat.value > 0 &&
                   !string.IsNullOrWhiteSpace(focusStat.basis) &&
                   focusStat.inputs != null &&
                   focusStat.inputs.Length > 0;
        }

        private static int CountRuntimeStateShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                if (ship?.RuntimeState?.liveState != null &&
                    !string.IsNullOrWhiteSpace(ship.RuntimeState.liveState.truthStatus))
                {
                    count++;
                }
            }

            return count;
        }

        private static bool HasRuntimeRefreshPolicy(NodeRuntimeStateLoader loader)
        {
            var policy = loader?.CurrentRuntimeState?.refreshPolicy;
            return policy != null &&
                   !string.IsNullOrWhiteSpace(policy.id) &&
                   policy.cadenceSeconds >= 60 &&
                   policy.staleAfterSeconds >= policy.cadenceSeconds &&
                   string.Equals(policy.mutationSafety, "read_only", StringComparison.OrdinalIgnoreCase);
        }

        private static int CountRuntimeRefreshFreshShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                if (string.Equals(ship?.RuntimeState?.refreshStatus?.freshness, "fresh", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountRuntimeRefreshTimestampedShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var refresh = ship?.RuntimeState?.refreshStatus;
                if (refresh != null &&
                    !string.IsNullOrWhiteSpace(refresh.observedAt) &&
                    !string.IsNullOrWhiteSpace(refresh.nextRefreshAfter) &&
                    !string.IsNullOrWhiteSpace(refresh.staleAt))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountRuntimeRefreshReadOnlyShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                if (string.Equals(ship?.RuntimeState?.refreshStatus?.commandSafety, "read_only", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountRoomPanelBackedShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null && telemetry.BoundPanelCount > 0)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountRoomPanelSurfaces(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                count += telemetry?.RoomPanelSurfaceCount ?? 0;
            }

            return count;
        }

        private static int CountRealLocalRoomPanels(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                count += telemetry?.RealLocalRoomPanelCount ?? 0;
            }

            return count;
        }

        private static int CountOpenableRoomPanels(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                count += telemetry?.OpenableRoomPanelCount ?? 0;
            }

            return count;
        }

        private static int CountRoomPanelProvenanceSurfaces(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                count += telemetry?.RoomPanelProvenanceCount ?? 0;
            }

            return count;
        }

        private static int CountRoomWayfindingMarkers(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                count += telemetry?.RoomWayfindingMarkerCount ?? 0;
            }

            return count;
        }

        private static int CountRoomWayfindingPresetBackedMarkers(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                count += telemetry?.RoomWayfindingPresetBackedCount ?? 0;
            }

            return count;
        }

        private static int CountRoomWayfindingGroupContextMarkers(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                count += telemetry?.RoomWayfindingGroupContextCount ?? 0;
            }

            return count;
        }

        private static int CountRoomWayfindingGroupShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var nodeId = ship?.Node?.id ?? string.Empty;
                if (!string.Equals(nodeId, "hapa-dev-proto", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(nodeId, "hapa-telemetry-node", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var telemetry = ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null &&
                    telemetry.RoomWayfindingMarkerCount > 0 &&
                    telemetry.RoomWayfindingPresetBackedCount == telemetry.RoomWayfindingMarkerCount &&
                    telemetry.RoomWayfindingGroupContextCount == telemetry.RoomWayfindingMarkerCount)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountOperationalRoomPanelGroupShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var nodeId = ship?.Node?.id ?? string.Empty;
                if (!string.Equals(nodeId, "hapa-dev-proto", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(nodeId, "hapa-telemetry-node", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var telemetry = ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null &&
                    telemetry.HasRoomPanelGroup("static_manifest") &&
                    telemetry.HasRoomPanelGroup("live_observation") &&
                    telemetry.HasRoomPanelGroup("duties") &&
                    telemetry.HasRoomPanelGroup("dependencies") &&
                    telemetry.HasRoomPanelGroup("safety"))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountOverwatchEventPanelShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null && telemetry.OverwatchEventCount > 0)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountFilteredOverwatchEventPanelShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null && telemetry.FilteredOverwatchEventCount > 0)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountCrewDutyReplayShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null &&
                    telemetry.CrewSlotCount > 0 &&
                    telemetry.CrewDutyAssignmentCount > 0 &&
                    telemetry.CrewDutySafeReplayOnly)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountCrewDutySafeReplayShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null && telemetry.CrewDutySafeReplayOnly)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountCrewDutyReplayInteriorPanelShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null && telemetry.CrewDutyReplayInteriorPanelCount > 0)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountCrewDutyReplayInteriorPanels(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null)
                {
                    count += telemetry.CrewDutyReplayInteriorPanelCount;
                }
            }

            return count;
        }

        private static int CountCrewDutyReplayTimelineItems(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null)
                {
                    count += telemetry.CrewDutyReplayTimelineItemCount;
                }
            }

            return count;
        }

        private static int CountCrewDutyReplayEvidenceLinkedItems(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null)
                {
                    count += telemetry.CrewDutyReplayEvidenceLinkedItemCount;
                }
            }

            return count;
        }

        private static int CountCrewDutyReplayTruthStatusItems(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null)
                {
                    count += telemetry.CrewDutyReplayTruthStatusItemCount;
                }
            }

            return count;
        }

        private static int CountCrewDutyReplayVisualOnlyPanelShips(NodeShipView[] ships)
        {
            var count = 0;
            foreach (var ship in ships)
            {
                var telemetry = ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
                if (telemetry != null &&
                    telemetry.CrewDutyReplayInteriorPanelCount > 0 &&
                    telemetry.CrewDutyReplayPanelsVisualOnly)
                {
                    count++;
                }
            }

            return count;
        }

        private static bool VerifyTelemetryOverwatchFilter(HapaNodeControlTelemetry telemetry, List<string> failures)
        {
            if (telemetry == null)
            {
                failures.Add("Telemetry Overwatch filter check is missing node telemetry.");
                return false;
            }

            var primary = telemetry.PrimaryOverwatchEvent;
            if (primary == null)
            {
                failures.Add("Telemetry Overwatch filter check could not find a primary event.");
                return false;
            }

            telemetry.SetOverwatchFilter(primary.actor, primary.type, primary.task_id, null);
            var matched = telemetry.HasActiveOverwatchFilter &&
                          telemetry.FilteredOverwatchEventCount > 0 &&
                          telemetry.PrimaryOverwatchEvent != null;
            if (!matched)
            {
                failures.Add("Telemetry Overwatch actor/type/task filter did not retain a readable matching event.");
            }

            telemetry.ClearOverwatchFilter();
            return matched;
        }

        private static bool VerifyOverwatchFilterControls(
            HapaInputRouter router,
            HapaNodeControlTelemetry telemetry,
            List<string> failures)
        {
            if (router == null || telemetry == null)
            {
                failures.Add("Overwatch filter control check is missing router or node telemetry.");
                return false;
            }

            if (!TryResolvePrimaryFilter(telemetry, out var filterKind, out var filterValue))
            {
                failures.Add("Overwatch filter control check could not resolve a usable primary event filter.");
                return false;
            }

            var targetId = ResolveTelemetryTargetId(telemetry);
            router.RefreshShipsFromScene();
            if (telemetry.ShipView != null)
            {
                router.SelectShip(telemetry.ShipView);
            }

            router.Execute(HapaCommand.Create(
                HapaCommandType.ApplyOverwatchFilter,
                HapaCommandSource.Demo,
                targetId,
                provenance: "Unity verifier apply Overwatch filter command. Read-only board view only.",
                filterKind: filterKind,
                filterValue: filterValue));

            var applied = telemetry.HasActiveOverwatchFilter &&
                          telemetry.FilteredOverwatchEventCount > 0 &&
                          telemetry.PrimaryOverwatchEvent != null &&
                          telemetry.LastCommandSummary.Contains(nameof(HapaCommandType.ApplyOverwatchFilter), StringComparison.Ordinal);
            if (!applied)
            {
                failures.Add("ApplyOverwatchFilter command did not update the selected node telemetry filter.");
            }

            router.Execute(HapaCommand.Create(
                HapaCommandType.ClearOverwatchFilter,
                HapaCommandSource.Demo,
                targetId,
                provenance: "Unity verifier clear Overwatch filter command. Read-only board view only."));

            router.Execute(HapaCommand.Create(
                HapaCommandType.CycleOverwatchFilter,
                HapaCommandSource.Demo,
                targetId,
                direction: 1,
                provenance: "Unity verifier cycle Overwatch filter command. Read-only board view only.",
                filterKind: "type"));

            var cycled = telemetry.HasActiveOverwatchFilter &&
                         telemetry.FilteredOverwatchEventCount > 0 &&
                         telemetry.PrimaryOverwatchEvent != null &&
                         telemetry.LastCommandSummary.Contains(nameof(HapaCommandType.CycleOverwatchFilter), StringComparison.Ordinal);
            if (!cycled)
            {
                failures.Add("CycleOverwatchFilter command did not land on a readable Overwatch event.");
            }

            router.Execute(HapaCommand.Create(
                HapaCommandType.ClearOverwatchFilter,
                HapaCommandSource.Demo,
                targetId,
                provenance: "Unity verifier clear Overwatch filter command. Read-only board view only."));

            var cleared = !telemetry.HasActiveOverwatchFilter && telemetry.FilteredOverwatchEventCount > 0;
            if (!cleared)
            {
                failures.Add("ClearOverwatchFilter command did not restore the readable recent-event view.");
            }

            return applied && cycled && cleared;
        }

        private static bool TryResolvePrimaryFilter(HapaNodeControlTelemetry telemetry, out string filterKind, out string filterValue)
        {
            filterKind = string.Empty;
            filterValue = string.Empty;

            var primary = telemetry?.PrimaryOverwatchEvent;
            if (primary == null)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(primary.actor))
            {
                filterKind = "actor";
                filterValue = primary.actor;
                return true;
            }

            if (!string.IsNullOrWhiteSpace(primary.type))
            {
                filterKind = "type";
                filterValue = primary.type;
                return true;
            }

            var taskId = !string.IsNullOrWhiteSpace(primary.task_id) ? primary.task_id : primary.payload?.taskId;
            if (!string.IsNullOrWhiteSpace(taskId))
            {
                filterKind = "task";
                filterValue = taskId;
                return true;
            }

            return false;
        }

        private static string ResolveTelemetryTargetId(HapaNodeControlTelemetry telemetry)
        {
            var shipId = HapaInputRouter.ShipId(telemetry?.ShipView);
            return string.IsNullOrWhiteSpace(shipId) ? telemetry?.NodeId ?? string.Empty : shipId;
        }

        private static BuildRecipeValidationSmokeSummary VerifyBuildRecipeValidation(
            BuildRecipeValidationLoader loader,
            List<string> failures)
        {
            var report = loader?.CurrentReport ?? loader?.LoadReport();
            var summary = new BuildRecipeValidationSmokeSummary
            {
                recipes = loader?.RecipeCount ?? 0,
                valid = loader?.ValidRecipeCount ?? 0,
                invalid = loader?.InvalidRecipeCount ?? 0,
                errors = loader?.ErrorCount ?? 0,
                warnings = loader?.WarningCount ?? 0,
                modulesAvailable = loader?.ModulesAvailable ?? 0,
                modulesWithPlacementHints = loader?.ModulesWithPlacementHints ?? 0,
                modulesWithScaleRanges = loader?.ModulesWithScaleRanges ?? 0,
                modulesWithSymmetryHints = loader?.ModulesWithSymmetryHints ?? 0,
                modulesWithCostBands = loader?.ModulesWithCostBands ?? 0,
                modulesWithNodeRoles = loader?.ModulesWithNodeRoles ?? 0,
                modulesWithVariantDestinations = loader?.ModulesWithVariantDestinations ?? 0,
                moduleMetadataErrors = loader?.ModuleMetadataErrors ?? 0,
                moduleMetadataWarnings = loader?.ModuleMetadataWarnings ?? 0,
                prefabWritesEnabled = loader?.PrefabWritesEnabled ?? false,
                sceneMutationEnabled = loader?.SceneMutationEnabled ?? false
            };

            if (loader == null || report == null || !loader.HasReport)
            {
                failures.Add("Build recipe validation report was not loaded.");
                return summary;
            }

            if (summary.recipes < 2 || summary.valid < 1 || summary.invalid < 1)
            {
                failures.Add("Build recipe validation expected at least one valid recipe and one invalid control recipe.");
            }

            if (summary.modulesAvailable < 8)
            {
                failures.Add("Build recipe validation module library is too small for MVP procedural scaffolding.");
            }

            if (summary.moduleMetadataErrors > 0)
            {
                failures.Add("Build module metadata has " + summary.moduleMetadataErrors + " completeness error(s).");
            }

            if (summary.modulesWithPlacementHints < summary.modulesAvailable ||
                summary.modulesWithScaleRanges < summary.modulesAvailable ||
                summary.modulesWithSymmetryHints < summary.modulesAvailable ||
                summary.modulesWithCostBands < summary.modulesAvailable ||
                summary.modulesWithNodeRoles < summary.modulesAvailable)
            {
                failures.Add("Build module metadata is incomplete; every module needs placement, scale, symmetry, cost band, and node-role metadata.");
            }

            if (summary.errors < 1)
            {
                failures.Add("Build recipe validation did not report readable errors for the invalid control recipe.");
            }

            if (summary.prefabWritesEnabled || summary.sceneMutationEnabled)
            {
                failures.Add("Build recipe validation must remain non-mutating in the MVP smoke path.");
            }

            return summary;
        }

        private static string BuildBuildRecipeJson(BuildRecipeValidationSmokeSummary summary)
        {
            return ",\"buildRecipes\":" + summary.recipes +
                   ",\"validBuildRecipes\":" + summary.valid +
                   ",\"invalidBuildRecipes\":" + summary.invalid +
                   ",\"buildRecipeErrors\":" + summary.errors +
                   ",\"buildRecipeWarnings\":" + summary.warnings +
                   ",\"buildModulesAvailable\":" + summary.modulesAvailable +
                   ",\"buildModulesWithPlacementHints\":" + summary.modulesWithPlacementHints +
                   ",\"buildModulesWithScaleRanges\":" + summary.modulesWithScaleRanges +
                   ",\"buildModulesWithSymmetryHints\":" + summary.modulesWithSymmetryHints +
                   ",\"buildModulesWithCostBands\":" + summary.modulesWithCostBands +
                   ",\"buildModulesWithNodeRoles\":" + summary.modulesWithNodeRoles +
                   ",\"buildModulesWithVariantDestinations\":" + summary.modulesWithVariantDestinations +
                   ",\"buildModuleMetadataErrors\":" + summary.moduleMetadataErrors +
                   ",\"buildModuleMetadataWarnings\":" + summary.moduleMetadataWarnings +
                   ",\"buildRecipePrefabWritesEnabled\":" + (summary.prefabWritesEnabled ? "true" : "false") +
                   ",\"buildRecipeSceneMutationEnabled\":" + (summary.sceneMutationEnabled ? "true" : "false");
        }

        private static BuildRecipePreviewSmokeSummary VerifyBuildRecipePreview(
            BuildRecipePreviewAssembler preview,
            BuildRecipeValidationSmokeSummary validation,
            List<string> failures)
        {
            var markers = UnityEngine.Object.FindObjectsByType<HapaBuildRecipePreviewMarker>(FindObjectsInactive.Include);
            var summary = new BuildRecipePreviewSmokeSummary
            {
                previews = preview?.PreviewedRecipeCount ?? 0,
                previewModules = preview?.PreviewModuleInstanceCount ?? 0,
                rejected = preview?.RejectedRecipeCount ?? 0,
                rejectionNotices = preview?.RejectionNoticeCount ?? 0,
                markers = markers.Length,
                promotionEligible = CountPromotionEligibleMarkers(markers),
                promotionDisabled = CountPromotionDisabledMarkers(markers),
                promotionGateMarkers = CountPromotionGateMarkers(markers),
                mutationDisabled = preview != null && !preview.PrefabWritesEnabled && !preview.SceneMutationPersistenceEnabled
            };

            if (preview == null)
            {
                failures.Add("Build recipe preview assembler is missing.");
                return summary;
            }

            if (summary.previews != validation.valid)
            {
                failures.Add("Build recipe preview count " + summary.previews + " did not match valid recipe count " + validation.valid + ".");
            }

            if (summary.previewModules < validation.valid)
            {
                failures.Add("Build recipe previews did not instantiate enough module instances.");
            }

            if (summary.rejected != validation.invalid || summary.rejectionNotices < validation.invalid)
            {
                failures.Add("Build recipe preview layer did not preserve invalid recipe rejection notices.");
            }

            if (summary.markers < validation.valid)
            {
                failures.Add("Build recipe preview markers are missing provenance/validator metadata.");
            }

            if (summary.promotionEligible < validation.valid)
            {
                failures.Add("Build recipe preview promotion gate did not mark all valid previews as eligible for human review.");
            }

            if (summary.promotionDisabled < summary.markers)
            {
                failures.Add("Build recipe preview promotion gate must keep all preview promotion disabled.");
            }

            if (summary.promotionGateMarkers < validation.valid)
            {
                failures.Add("Build recipe preview promotion gate markers are missing human-review/provenance data.");
            }

            if (!summary.mutationDisabled)
            {
                failures.Add("Build recipe preview assembler must keep prefab writes and persistent scene mutation disabled.");
            }

            return summary;
        }

        private static string BuildBuildRecipePreviewJson(BuildRecipePreviewSmokeSummary summary)
        {
            return ",\"buildRecipePreviews\":" + summary.previews +
                   ",\"buildRecipePreviewModules\":" + summary.previewModules +
                   ",\"rejectedBuildRecipePreviews\":" + summary.rejected +
                   ",\"buildRecipeRejectionNotices\":" + summary.rejectionNotices +
                   ",\"buildRecipePreviewMarkers\":" + summary.markers +
                   ",\"buildRecipePromotionEligible\":" + summary.promotionEligible +
                   ",\"buildRecipePromotionDisabled\":" + summary.promotionDisabled +
                   ",\"buildRecipePromotionGateMarkers\":" + summary.promotionGateMarkers +
                   ",\"buildRecipePreviewMutationDisabled\":" + (summary.mutationDisabled ? "true" : "false");
        }

        private static BuildRecipePromotionSmokeSummary VerifyBuildRecipePromotionProtocol(
            BuildRecipePromotionProtocolLoader loader,
            BuildRecipePreviewAssembler preview,
            BuildRecipeValidationSmokeSummary validation,
            List<string> failures)
        {
            var protocol = loader?.CurrentProtocol ?? loader?.LoadProtocol();
            var markers = UnityEngine.Object.FindObjectsByType<HapaBuildRecipePreviewMarker>(FindObjectsInactive.Include);
            var summary = new BuildRecipePromotionSmokeSummary
            {
                loaded = loader != null && protocol != null && loader.HasProtocol,
                safeMode = loader != null && loader.SafeMode,
                requiresHumanConfirmation = loader != null && loader.RequiresHumanConfirmation,
                promotionEnabledFlag = loader != null && loader.PromotionEnabled,
                reviewEntries = loader?.ReviewEntryCount ?? protocol?.summary?.reviewEntries ?? 0,
                humanConfirmationRequired = loader?.HumanConfirmationRequiredCount ?? protocol?.summary?.humanConfirmationRequired ?? 0,
                promotionEnabledCount = loader?.PromotionEnabledCount ?? protocol?.summary?.promotionEnabled ?? 0,
                mutationDisabled = loader != null &&
                                   loader.MutationDisabled &&
                                   preview != null &&
                                   !preview.PrefabWritesEnabled &&
                                   !preview.SceneMutationPersistenceEnabled,
                markerProtocolMatches = CountPromotionProtocolMatchedMarkers(markers),
                markerConfirmations = CountPromotionConfirmationMarkers(markers),
                markerConfirmationPhrases = CountPromotionConfirmationPhraseMarkers(markers)
            };

            if (!summary.loaded)
            {
                failures.Add("Build recipe promotion confirmation protocol was not loaded.");
                return summary;
            }

            if (!summary.safeMode || !summary.mutationDisabled)
            {
                failures.Add("Build recipe promotion protocol must remain in safe mode with mutation disabled.");
            }

            if (!summary.requiresHumanConfirmation)
            {
                failures.Add("Build recipe promotion protocol must require explicit human confirmation.");
            }

            if (summary.reviewEntries != validation.valid)
            {
                failures.Add("Build recipe promotion review queue " + summary.reviewEntries + " did not match valid recipe count " + validation.valid + ".");
            }

            if (summary.humanConfirmationRequired < validation.valid)
            {
                failures.Add("Build recipe promotion protocol did not require confirmation for every valid recipe.");
            }

            if (summary.promotionEnabledFlag || summary.promotionEnabledCount > 0)
            {
                failures.Add("Build recipe promotion protocol must keep promotion disabled in the MVP.");
            }

            if (summary.markerProtocolMatches < validation.valid)
            {
                failures.Add("Build recipe preview markers did not bind to all promotion review entries.");
            }

            if (summary.markerConfirmations < validation.valid || summary.markerConfirmationPhrases < validation.valid)
            {
                failures.Add("Build recipe preview markers are missing confirmation phrase or destination metadata.");
            }

            return summary;
        }

        private static string BuildBuildRecipePromotionJson(BuildRecipePromotionSmokeSummary summary)
        {
            return ",\"buildPromotionProtocolLoaded\":" + (summary.loaded ? "true" : "false") +
                   ",\"buildPromotionProtocolSafeMode\":" + (summary.safeMode ? "true" : "false") +
                   ",\"buildPromotionRequiresHumanConfirmation\":" + (summary.requiresHumanConfirmation ? "true" : "false") +
                   ",\"buildPromotionReviewEntries\":" + summary.reviewEntries +
                   ",\"buildPromotionHumanConfirmations\":" + summary.humanConfirmationRequired +
                   ",\"buildPromotionEnabledFlag\":" + (summary.promotionEnabledFlag ? "true" : "false") +
                   ",\"buildPromotionEnabledCount\":" + summary.promotionEnabledCount +
                   ",\"buildPromotionMutationDisabled\":" + (summary.mutationDisabled ? "true" : "false") +
                   ",\"buildPromotionMarkerProtocolMatches\":" + summary.markerProtocolMatches +
                   ",\"buildPromotionMarkerConfirmations\":" + summary.markerConfirmations +
                   ",\"buildPromotionMarkerConfirmationPhrases\":" + summary.markerConfirmationPhrases;
        }

        private static BuildRecipePromotionDryRunSmokeSummary VerifyBuildRecipePromotionDryRun(
            BuildRecipePromotionDryRunLoader loader,
            List<string> failures)
        {
            var document = loader?.CurrentDryRun ?? loader?.LoadDryRun();
            var summary = new BuildRecipePromotionDryRunSmokeSummary
            {
                loaded = loader != null && document != null,
                safeMode = loader != null && loader.SafeMode,
                proposalOnly = loader != null && loader.ProposalOnly,
                dryRunOnly = loader != null && loader.DryRunOnly,
                promotionDisabled = loader != null && loader.PromotionDisabled,
                commandAttempts = loader?.CommandAttemptCount ?? document?.summary?.commandAttempts ?? 0,
                missingConfirmationRefused = loader != null && loader.MissingConfirmationRefused,
                wrongConfirmationRefused = loader != null && loader.WrongConfirmationRefused,
                acceptedDryRuns = loader?.AcceptedDryRunCount ?? document?.summary?.acceptedDryRuns ?? 0,
                proposedChanges = loader?.ProposedChangeCount ?? document?.summary?.proposedChanges ?? 0,
                mutationDisabled = loader != null && loader.MutationDisabled,
                boardEventProposalReady = loader != null && loader.BoardEventProposalReady
            };

            if (!summary.loaded)
            {
                failures.Add("Build recipe promotion dry-run command envelope is missing.");
                return summary;
            }

            if (!summary.safeMode || !summary.proposalOnly || !summary.dryRunOnly || !summary.promotionDisabled)
            {
                failures.Add("Build recipe promotion dry-run must stay safe-mode, proposal-only, dry-run-only, and promotion disabled.");
            }

            if (summary.commandAttempts < 3 ||
                !summary.missingConfirmationRefused ||
                !summary.wrongConfirmationRefused ||
                summary.acceptedDryRuns < 1)
            {
                failures.Add("Build recipe promotion dry-run must refuse missing/wrong confirmations and accept exact phrases only as dry-run.");
            }

            if (summary.proposedChanges < 1)
            {
                failures.Add("Build recipe promotion dry-run must list proposed changes as text.");
            }

            if (!summary.mutationDisabled)
            {
                failures.Add("Build recipe promotion dry-run must keep all mutation channels disabled.");
            }

            if (!summary.boardEventProposalReady)
            {
                failures.Add("Build recipe promotion dry-run must expose a proposal-only board event template.");
            }

            return summary;
        }

        private static string BuildBuildRecipePromotionDryRunJson(BuildRecipePromotionDryRunSmokeSummary summary)
        {
            return ",\"buildPromotionDryRunLoaded\":" + (summary.loaded ? "true" : "false") +
                   ",\"buildPromotionDryRunSafeMode\":" + (summary.safeMode ? "true" : "false") +
                   ",\"buildPromotionDryRunProposalOnly\":" + (summary.proposalOnly ? "true" : "false") +
                   ",\"buildPromotionDryRunOnly\":" + (summary.dryRunOnly ? "true" : "false") +
                   ",\"buildPromotionDryRunPromotionDisabled\":" + (summary.promotionDisabled ? "true" : "false") +
                   ",\"buildPromotionDryRunCommandAttempts\":" + summary.commandAttempts +
                   ",\"buildPromotionDryRunMissingRefused\":" + (summary.missingConfirmationRefused ? "true" : "false") +
                   ",\"buildPromotionDryRunWrongRefused\":" + (summary.wrongConfirmationRefused ? "true" : "false") +
                   ",\"buildPromotionDryRunAccepted\":" + summary.acceptedDryRuns +
                   ",\"buildPromotionDryRunProposedChanges\":" + summary.proposedChanges +
                   ",\"buildPromotionDryRunMutationDisabled\":" + (summary.mutationDisabled ? "true" : "false") +
                   ",\"buildPromotionDryRunBoardEventReady\":" + (summary.boardEventProposalReady ? "true" : "false");
        }

        private static BuildRecipeReviewConsoleSmokeSummary VerifyBuildRecipeReviewConsole(
            BuildRecipePreviewAssembler preview,
            BuildRecipeValidationSmokeSummary validation,
            List<string> failures)
        {
            var console = UnityEngine.Object.FindAnyObjectByType<BuildRecipeReviewConsole>();
            var selectors = UnityEngine.Object.FindObjectsByType<HapaBuildRecipePreviewSelectable>(FindObjectsInactive.Include);
            var beforeSelection = console?.SelectedRecipeId ?? string.Empty;
            var changed = console != null && console.SelectNextPreview() && !string.Equals(beforeSelection, console.SelectedRecipeId, StringComparison.OrdinalIgnoreCase);
            if (changed)
            {
                console.SelectPreview(beforeSelection);
            }

            var summary = new BuildRecipeReviewConsoleSmokeSummary
            {
                present = console != null,
                ready = console != null && console.ConsoleReady,
                previewCards = console?.PreviewCount ?? 0,
                invalidRecipes = console?.InvalidRecipeCount ?? 0,
                invalidErrors = console?.InvalidErrorCount ?? 0,
                selectedHasHash = console != null && console.SelectedPreviewHasHash,
                selectedHasSourceCards = console != null && console.SelectedPreviewHasSourceCards,
                requiresConfirmation = console != null && console.SelectedPreviewRequiresConfirmation,
                promotionDisabled = console != null && console.SelectedPreviewPromotionDisabled,
                rejectionDetailVisible = console != null && console.RejectionDetailVisible,
                selectablePreviews = selectors.Length,
                selectionChanged = changed
            };

            if (preview == null || console == null)
            {
                failures.Add("Build recipe review console is missing.");
                return summary;
            }

            if (!summary.ready)
            {
                failures.Add("Build recipe review console is not ready.");
            }

            if (summary.previewCards < validation.valid)
            {
                failures.Add("Build recipe review console did not expose every valid preview.");
            }

            if (summary.invalidRecipes < validation.invalid || summary.invalidErrors < validation.errors)
            {
                failures.Add("Build recipe review console did not expose invalid recipe error details.");
            }

            if (!summary.selectedHasHash || !summary.selectedHasSourceCards)
            {
                failures.Add("Build recipe review console selected preview is missing validator/source-card details.");
            }

            if (!summary.requiresConfirmation || !summary.promotionDisabled)
            {
                failures.Add("Build recipe review console must show confirmation required and promotion disabled.");
            }

            if (!summary.rejectionDetailVisible)
            {
                failures.Add("Build recipe review console is missing invalid control recipe detail.");
            }

            if (summary.selectablePreviews < validation.valid || !summary.selectionChanged)
            {
                failures.Add("Build recipe review console preview selection did not cycle across valid previews.");
            }

            return summary;
        }

        private static string BuildBuildRecipeReviewJson(BuildRecipeReviewConsoleSmokeSummary summary)
        {
            return ",\"buildReviewConsolePresent\":" + (summary.present ? "true" : "false") +
                   ",\"buildReviewConsoleReady\":" + (summary.ready ? "true" : "false") +
                   ",\"buildReviewConsolePreviewCards\":" + summary.previewCards +
                   ",\"buildReviewConsoleInvalidRecipes\":" + summary.invalidRecipes +
                   ",\"buildReviewConsoleInvalidErrors\":" + summary.invalidErrors +
                   ",\"buildReviewConsoleSelectedHasHash\":" + (summary.selectedHasHash ? "true" : "false") +
                   ",\"buildReviewConsoleSelectedHasSourceCards\":" + (summary.selectedHasSourceCards ? "true" : "false") +
                   ",\"buildReviewConsoleRequiresConfirmation\":" + (summary.requiresConfirmation ? "true" : "false") +
                   ",\"buildReviewConsolePromotionDisabled\":" + (summary.promotionDisabled ? "true" : "false") +
                   ",\"buildReviewConsoleRejectionDetailVisible\":" + (summary.rejectionDetailVisible ? "true" : "false") +
                   ",\"buildReviewConsoleSelectablePreviews\":" + summary.selectablePreviews +
                   ",\"buildReviewConsoleSelectionChanged\":" + (summary.selectionChanged ? "true" : "false");
        }

        private static GameMatchLayerSmokeSummary VerifyGameMatchLayer(
            GameMatchLayerLoader loader,
            List<string> failures)
        {
            var document = loader?.CurrentLayer ?? loader?.LoadLayer();
            var summary = new GameMatchLayerSmokeSummary
            {
                loaded = loader != null && document != null,
                safeMode = loader != null && loader.SafeMode,
                canonMutationDisabled = loader != null && loader.CanonMutationDisabled,
                resourceCount = loader?.ResourceCount ?? document?.summary?.resourceCount ?? 0,
                ruleCount = loader?.RuleCount ?? document?.summary?.ruleCount ?? 0,
                proposalCount = loader?.ProposalCount ?? document?.summary?.proposalCount ?? 0,
                proposalTaskTemplates = loader?.ProposalTaskTemplateCount ?? document?.summary?.proposalTaskTemplates ?? 0,
                requiredResourcesPresent = loader != null && loader.RequiredResourcesPresent,
                proposalCostsComplete = loader != null && loader.ProposalCostsComplete,
                directMutationDisabled = loader != null && loader.DirectMutationDisabled,
                promotionProtocolReferenced = loader != null && loader.PromotionPathReferencesProtocol
            };

            if (!summary.loaded)
            {
                failures.Add("Game match layer protocol is missing.");
                return summary;
            }

            if (!summary.safeMode || !summary.canonMutationDisabled || !summary.directMutationDisabled)
            {
                failures.Add("Game match layer must keep safe mode on and direct Unity/repo/service mutation disabled.");
            }

            if (summary.resourceCount < 6 || !summary.requiredResourcesPresent)
            {
                failures.Add("Game match layer is missing one or more required resources.");
            }

            if (summary.ruleCount < 4)
            {
                failures.Add("Game match layer must define artifact, card merge, orbit, and promotion rules.");
            }

            if (summary.proposalCount < 3 || summary.proposalTaskTemplates < summary.proposalCount)
            {
                failures.Add("Game match layer proposals must each expose an Overwatch task template.");
            }

            if (!summary.proposalCostsComplete)
            {
                failures.Add("Game match layer proposals must include complete resource costs.");
            }

            if (!summary.promotionProtocolReferenced)
            {
                failures.Add("Game match layer promotion rule must reference the build promotion protocol.");
            }

            return summary;
        }

        private static string BuildGameMatchLayerJson(GameMatchLayerSmokeSummary summary)
        {
            return ",\"gameMatchLayerLoaded\":" + (summary.loaded ? "true" : "false") +
                   ",\"gameMatchLayerSafeMode\":" + (summary.safeMode ? "true" : "false") +
                   ",\"gameMatchLayerCanonMutationDisabled\":" + (summary.canonMutationDisabled ? "true" : "false") +
                   ",\"gameMatchLayerResourceCount\":" + summary.resourceCount +
                   ",\"gameMatchLayerRuleCount\":" + summary.ruleCount +
                   ",\"gameMatchLayerProposalCount\":" + summary.proposalCount +
                   ",\"gameMatchLayerProposalTaskTemplates\":" + summary.proposalTaskTemplates +
                   ",\"gameMatchLayerRequiredResourcesPresent\":" + (summary.requiredResourcesPresent ? "true" : "false") +
                   ",\"gameMatchLayerProposalCostsComplete\":" + (summary.proposalCostsComplete ? "true" : "false") +
                   ",\"gameMatchLayerDirectMutationDisabled\":" + (summary.directMutationDisabled ? "true" : "false") +
                   ",\"gameMatchLayerPromotionProtocolReferenced\":" + (summary.promotionProtocolReferenced ? "true" : "false");
        }

        private static PlayableMatchLoopV3SmokeSummary VerifyPlayableMatchLoopV3(
            PlayableMatchLoopV3Controller controller,
            List<string> failures)
        {
            var summary = new PlayableMatchLoopV3SmokeSummary
            {
                loaded = controller != null && controller.Loaded,
                choiceCount = controller?.ChoiceCount ?? 0,
                visibleChoices = controller?.VisibleChoiceCount ?? 0,
                visibleResourceFeedback = controller?.VisibleResourceFeedbackCount ?? 0,
                visibleOrbitFeedback = controller?.VisibleOrbitFeedbackCount ?? 0,
                choicesWithCompleteFeedback = controller?.ChoicesWithCompleteFeedback ?? 0,
                proposalOnly = controller != null && controller.ProposalOnly,
                reviewPaused = controller != null && controller.ReviewPaused,
                canonArtifactOwnershipMutationDisabled = controller != null && controller.CanonArtifactOwnershipMutationDisabled,
                canonFleetMutationDisabled = controller != null && controller.CanonFleetMutationDisabled,
                runtimeMutationSafe = controller != null && controller.RuntimeMutationSafe
            };

            if (!summary.loaded)
            {
                failures.Add("Playable match loop v3 controller or generated contract is missing.");
                return summary;
            }

            for (var i = 0; i < Math.Min(3, summary.choiceCount); i++)
            {
                controller.ApplyChoice(i);
            }

            summary.visibleChoices = controller.VisibleChoiceCount;
            summary.visibleResourceFeedback = controller.VisibleResourceFeedbackCount;
            summary.visibleOrbitFeedback = controller.VisibleOrbitFeedbackCount;
            summary.choicesWithCompleteFeedback = controller.ChoicesWithCompleteFeedback;

            if (summary.choiceCount < 3 ||
                summary.visibleChoices < 3 ||
                summary.visibleResourceFeedback < 18 ||
                summary.visibleOrbitFeedback < 3 ||
                summary.choicesWithCompleteFeedback < 3)
            {
                failures.Add("Playable match loop v3 must expose at least three choices with visible orbit/resource feedback.");
            }

            if (!summary.proposalOnly || !summary.reviewPaused)
            {
                failures.Add("Playable match loop v3 must remain proposal-only and review-paused.");
            }

            if (!summary.canonArtifactOwnershipMutationDisabled ||
                !summary.canonFleetMutationDisabled ||
                !summary.runtimeMutationSafe)
            {
                failures.Add("Playable match loop v3 must not mutate canon artifact ownership, fleet, repo, services, credentials, scenes, prefabs, or generated assets.");
            }

            return summary;
        }

        private static string BuildPlayableMatchLoopV3Json(PlayableMatchLoopV3SmokeSummary summary)
        {
            return ",\"playableMatchLoopV3Loaded\":" + (summary.loaded ? "true" : "false") +
                   ",\"playableMatchLoopV3Choices\":" + summary.choiceCount +
                   ",\"playableMatchLoopV3VisibleChoices\":" + summary.visibleChoices +
                   ",\"playableMatchLoopV3ResourceFeedback\":" + summary.visibleResourceFeedback +
                   ",\"playableMatchLoopV3OrbitFeedback\":" + summary.visibleOrbitFeedback +
                   ",\"playableMatchLoopV3CompleteFeedbackChoices\":" + summary.choicesWithCompleteFeedback +
                   ",\"playableMatchLoopV3ProposalOnly\":" + (summary.proposalOnly ? "true" : "false") +
                   ",\"playableMatchLoopV3ReviewPaused\":" + (summary.reviewPaused ? "true" : "false") +
                   ",\"playableMatchLoopV3CanonArtifactMutationDisabled\":" + (summary.canonArtifactOwnershipMutationDisabled ? "true" : "false") +
                   ",\"playableMatchLoopV3CanonFleetMutationDisabled\":" + (summary.canonFleetMutationDisabled ? "true" : "false") +
                   ",\"playableMatchLoopV3RuntimeMutationSafe\":" + (summary.runtimeMutationSafe ? "true" : "false");
        }

        private static CrewDutyReplaySmokeSummary VerifyCrewDutyReplay(
            CrewDutyReplayLoader loader,
            NodeShipView[] ships,
            List<string> failures)
        {
            var document = loader?.CurrentReplay ?? loader?.LoadReplay();
            var summary = new CrewDutyReplaySmokeSummary
            {
                nodes = loader?.NodeCount ?? document?.summary?.nodeCount ?? 0,
                ships = CountCrewDutyReplayShips(ships),
                safeReplayShips = CountCrewDutySafeReplayShips(ships),
                crewSlots = loader?.CrewSlotCount ?? document?.summary?.crewSlots ?? 0,
                assignedDuties = loader?.AssignedDutyCount ?? document?.summary?.assignedDuties ?? 0,
                replayEvents = loader?.ReplayEventCount ?? document?.summary?.replayEvents ?? 0,
                mappedBoardTasks = loader?.MappedBoardTaskCount ?? document?.summary?.mappedBoardTasks ?? 0,
                identityRecords = loader?.IdentityRecordCount ?? document?.summary?.identityRecords ?? 0,
                humanIdentityRecords = loader?.HumanIdentityRecordCount ?? document?.summary?.humanIdentityRecords ?? 0,
                avatarIdentityRecords = loader?.AvatarIdentityRecordCount ?? document?.summary?.avatarIdentityRecords ?? 0,
                agentIdentityRecords = loader?.AgentIdentityRecordCount ?? document?.summary?.agentIdentityRecords ?? 0,
                cronIdentityRecords = loader?.CronIdentityRecordCount ?? document?.summary?.cronIdentityRecords ?? 0,
                serviceDutyIdentityRecords = loader?.ServiceDutyIdentityRecordCount ?? document?.summary?.serviceDutyIdentityRecords ?? 0,
                placeholderIdentityRecords = loader?.PlaceholderIdentityRecordCount ?? document?.summary?.placeholderIdentityRecords ?? 0,
                authorityDisabledRecords = loader?.AuthorityDisabledRecordCount ?? document?.summary?.authorityDisabledRecords ?? 0,
                timelinePanelShips = CountCrewDutyReplayInteriorPanelShips(ships),
                timelinePanels = CountCrewDutyReplayInteriorPanels(ships),
                timelineItems = CountCrewDutyReplayTimelineItems(ships),
                timelineEvidenceItems = CountCrewDutyReplayEvidenceLinkedItems(ships),
                timelineTruthStatusItems = CountCrewDutyReplayTruthStatusItems(ships),
                timelineVisualOnlyPanelShips = CountCrewDutyReplayVisualOnlyPanelShips(ships),
                safeReplayOnly = loader != null && loader.SafeReplayOnly
            };

            if (loader == null || document == null || !loader.HasReplay)
            {
                failures.Add("Crew duty replay document was not loaded.");
                return summary;
            }

            if (summary.nodes < ships.Length)
            {
                failures.Add("Crew duty replay expected a node record for every spawned ship, found " + summary.nodes + " for " + ships.Length + " ships.");
            }

            if (summary.ships != ships.Length)
            {
                failures.Add("Crew duty replay did not bind safe crew/duty records to every ship telemetry panel, found " + summary.ships + " of " + ships.Length + ".");
            }

            if (summary.safeReplayShips != ships.Length)
            {
                failures.Add("Crew duty replay safety marker was not present on every ship telemetry panel.");
            }

            if (summary.crewSlots < ships.Length || summary.assignedDuties < ships.Length)
            {
                failures.Add("Crew duty replay needs at least one crew slot and duty per ship.");
            }

            if (summary.replayEvents < 1 || summary.mappedBoardTasks < 1)
            {
                failures.Add("Crew duty replay should include at least one visual replay event mapped from the Overwatch board.");
            }

            if (!summary.safeReplayOnly)
            {
                failures.Add("Crew duty replay must remain visual-only with mutation disabled.");
            }

            if (summary.identityRecords < summary.crewSlots)
            {
                failures.Add("Crew identity linkage must provide one identity record per crew slot.");
            }

            if (summary.humanIdentityRecords < 1 || summary.avatarIdentityRecords < 1 || summary.agentIdentityRecords < 1 || summary.cronIdentityRecords < 1 || summary.serviceDutyIdentityRecords < 1 || summary.placeholderIdentityRecords < 1)
            {
                failures.Add("Crew identity linkage must distinguish human, avatar, agent, cron, service-duty, and placeholder provenance.");
            }

            if (summary.authorityDisabledRecords != summary.identityRecords)
            {
                failures.Add("Crew identity linkage must keep execution authority disabled for every identity record.");
            }

            if (summary.timelinePanelShips < 2 || summary.timelinePanels < 2)
            {
                failures.Add("Crew duty replay UI must show timeline panels inside at least two ship interiors, found panelShips=" + summary.timelinePanelShips + ", panels=" + summary.timelinePanels + ".");
            }

            if (summary.timelineItems < 2)
            {
                failures.Add("Crew duty replay UI needs visible replay timeline items, found " + summary.timelineItems + ".");
            }

            if (summary.timelineEvidenceItems < summary.timelineItems ||
                summary.timelineTruthStatusItems < summary.timelineItems)
            {
                failures.Add("Crew duty replay UI timeline items must expose board/runtime evidence and truth status. items=" + summary.timelineItems + ", evidence=" + summary.timelineEvidenceItems + ", truth=" + summary.timelineTruthStatusItems + ".");
            }

            if (summary.timelineVisualOnlyPanelShips < summary.timelinePanelShips)
            {
                failures.Add("Crew duty replay UI panels must remain visual-only with no job, automation, or service execution authority.");
            }

            return summary;
        }

        private static string BuildCrewDutyReplayJson(CrewDutyReplaySmokeSummary summary)
        {
            return ",\"crewDutyReplayNodes\":" + summary.nodes +
                   ",\"crewDutyReplayShips\":" + summary.ships +
                   ",\"crewDutySafeReplayShips\":" + summary.safeReplayShips +
                   ",\"crewDutySlots\":" + summary.crewSlots +
                   ",\"crewDutyAssignments\":" + summary.assignedDuties +
                   ",\"crewReplayEvents\":" + summary.replayEvents +
                   ",\"crewMappedBoardTasks\":" + summary.mappedBoardTasks +
                   ",\"crewIdentityRecords\":" + summary.identityRecords +
                   ",\"crewHumanIdentityRecords\":" + summary.humanIdentityRecords +
                   ",\"crewAvatarIdentityRecords\":" + summary.avatarIdentityRecords +
                   ",\"crewAgentIdentityRecords\":" + summary.agentIdentityRecords +
                   ",\"crewCronIdentityRecords\":" + summary.cronIdentityRecords +
                   ",\"crewServiceDutyIdentityRecords\":" + summary.serviceDutyIdentityRecords +
                   ",\"crewPlaceholderIdentityRecords\":" + summary.placeholderIdentityRecords +
                   ",\"crewAuthorityDisabledRecords\":" + summary.authorityDisabledRecords +
                   ",\"crewDutyTimelinePanelShips\":" + summary.timelinePanelShips +
                   ",\"crewDutyTimelinePanels\":" + summary.timelinePanels +
                   ",\"crewDutyTimelineItems\":" + summary.timelineItems +
                   ",\"crewDutyTimelineEvidenceItems\":" + summary.timelineEvidenceItems +
                   ",\"crewDutyTimelineTruthStatusItems\":" + summary.timelineTruthStatusItems +
                   ",\"crewDutyTimelineVisualOnlyPanelShips\":" + summary.timelineVisualOnlyPanelShips +
                   ",\"crewDutySafeReplayOnly\":" + (summary.safeReplayOnly ? "true" : "false");
        }

        private static int CountPromotionEligibleMarkers(HapaBuildRecipePreviewMarker[] markers)
        {
            var count = 0;
            for (var i = 0; i < markers.Length; i++)
            {
                if (markers[i] != null && markers[i].PromotionEligibleForReview)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountPromotionDisabledMarkers(HapaBuildRecipePreviewMarker[] markers)
        {
            var count = 0;
            for (var i = 0; i < markers.Length; i++)
            {
                if (markers[i] != null && !markers[i].PromotionEnabled)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountPromotionGateMarkers(HapaBuildRecipePreviewMarker[] markers)
        {
            var count = 0;
            for (var i = 0; i < markers.Length; i++)
            {
                var marker = markers[i];
                if (marker != null &&
                    string.Equals(marker.PromotionGate, "human_review_required", StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(marker.ValidatorHash) &&
                    marker.SourceCardIds != null &&
                    marker.SourceCardIds.Length > 0)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountPromotionProtocolMatchedMarkers(HapaBuildRecipePreviewMarker[] markers)
        {
            var count = 0;
            for (var i = 0; i < markers.Length; i++)
            {
                if (markers[i] != null && markers[i].PromotionProtocolMatched)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountPromotionConfirmationMarkers(HapaBuildRecipePreviewMarker[] markers)
        {
            var count = 0;
            for (var i = 0; i < markers.Length; i++)
            {
                var marker = markers[i];
                if (marker != null &&
                    marker.PromotionConfirmationRequired &&
                    !marker.PromotionEnabled &&
                    string.Equals(marker.PromotionGate, "human_review_required", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountPromotionConfirmationPhraseMarkers(HapaBuildRecipePreviewMarker[] markers)
        {
            var count = 0;
            for (var i = 0; i < markers.Length; i++)
            {
                var marker = markers[i];
                if (marker != null &&
                    !string.IsNullOrWhiteSpace(marker.PromotionConfirmationPhrase) &&
                    !string.IsNullOrWhiteSpace(marker.PromotionProposedDestination) &&
                    marker.PromotionProposedDestination.StartsWith(
                        "Assets/HapaBlackHorizon/Prefabs/GeneratedCandidates/",
                        StringComparison.Ordinal))
                {
                    count++;
                }
            }

            return count;
        }

        private static bool VerifyPhoneBridgeCommand(HapaInputRouter router, HapaPhoneDeckBridge bridge, List<string> failures)
        {
            if (router == null || bridge == null)
            {
                failures.Add("Phone bridge command check is missing router or bridge.");
                return false;
            }

            var reachedRouter = false;
            HapaCommand receivedCommand = default;
            void Handler(HapaCommand command)
            {
                if (command.source == HapaCommandSource.PhoneBridge)
                {
                    reachedRouter = true;
                    receivedCommand = command;
                }
            }

            router.CommandIssued += Handler;
            try
            {
                var payload = "{\n" +
                              "  \"command\": \"PlayNodeDutyCard\",\n" +
                              "  \"targetId\": \"hapa-telemetry-node\",\n" +
                              "  \"cardId\": \"phone-node-duty-pulse\",\n" +
                              "  \"socketId\": \"node-control-healthpatrol\",\n" +
                "  \"provenance\": \"Unity verifier phone bridge command. Safe visual path only.\"\n" +
                              "}\n";
                File.WriteAllText(bridge.CommandFilePath, payload);
                File.SetLastWriteTimeUtc(bridge.CommandFilePath, DateTime.UtcNow.AddMinutes(2));
                var accepted = bridge.ProcessPendingCommandNow();
                if (!accepted || !bridge.LastCommandAccepted)
                {
                    failures.Add("HapaPhoneDeckBridge did not accept verifier command JSON.");
                    return false;
                }

                if (!reachedRouter || receivedCommand.type != HapaCommandType.PlayNodeDutyCard)
                {
                    failures.Add("HapaPhoneDeckBridge command did not reach HapaInputRouter as a PlayNodeDutyCard.");
                    return false;
                }

                return true;
            }
            finally
            {
                router.CommandIssued -= Handler;
            }
        }

        private static bool VerifyPhoneOverwatchFilterCommand(
            HapaInputRouter router,
            HapaPhoneDeckBridge bridge,
            HapaNodeControlTelemetry telemetry,
            List<string> failures)
        {
            if (router == null || bridge == null || telemetry == null)
            {
                failures.Add("Phone Overwatch filter command check is missing router, bridge, or telemetry.");
                return false;
            }

            if (!TryResolvePrimaryFilter(telemetry, out var filterKind, out var filterValue))
            {
                failures.Add("Phone Overwatch filter command check could not resolve a usable primary event filter.");
                return false;
            }

            var reachedRouter = false;
            HapaCommand receivedCommand = default;
            void Handler(HapaCommand command)
            {
                if (command.source == HapaCommandSource.PhoneBridge)
                {
                    reachedRouter = true;
                    receivedCommand = command;
                }
            }

            router.CommandIssued += Handler;
            try
            {
                telemetry.ClearOverwatchFilter();
                var payload = "{\n" +
                              "  \"commandId\": \"unity-phone-overwatch-filter-command\",\n" +
                              "  \"command\": \"ApplyOverwatchFilter\",\n" +
                              "  \"targetId\": \"" + ResolveTelemetryTargetId(telemetry) + "\",\n" +
                              "  \"filterKind\": \"" + EscapeJson(filterKind) + "\",\n" +
                              "  \"filterValue\": \"" + EscapeJson(filterValue) + "\",\n" +
                              "  \"provenance\": \"Unity verifier phone Overwatch filter command. Read-only board view only.\"\n" +
                              "}\n";
                File.WriteAllText(bridge.CommandFilePath, payload);
                File.SetLastWriteTimeUtc(bridge.CommandFilePath, DateTime.UtcNow.AddMinutes(2));
                var accepted = bridge.ProcessPendingCommandNow();
                var matched = telemetry.HasActiveOverwatchFilter &&
                              telemetry.FilteredOverwatchEventCount > 0 &&
                              telemetry.PrimaryOverwatchEvent != null;

                telemetry.ClearOverwatchFilter();
                if (!accepted || !bridge.LastCommandAccepted)
                {
                    failures.Add("HapaPhoneDeckBridge did not accept verifier Overwatch filter command JSON.");
                    return false;
                }

                if (!reachedRouter || receivedCommand.type != HapaCommandType.ApplyOverwatchFilter)
                {
                    failures.Add("HapaPhoneDeckBridge command did not reach HapaInputRouter as an ApplyOverwatchFilter.");
                    return false;
                }

                if (!matched)
                {
                    failures.Add("HapaPhoneDeckBridge ApplyOverwatchFilter did not update the telemetry event filter.");
                    return false;
                }

                return true;
            }
            finally
            {
                router.CommandIssued -= Handler;
            }
        }

        private static bool VerifyWebSocketBridgeCommand(HapaInputRouter router, HapaWebSocketCommandBridge bridge, List<string> failures)
        {
            if (router == null || bridge == null)
            {
                failures.Add("WebSocket bridge command check is missing router or bridge.");
                return false;
            }

            var reachedRouter = false;
            HapaCommand receivedCommand = default;
            void Handler(HapaCommand command)
            {
                if (command.source == HapaCommandSource.WebSocketBridge)
                {
                    reachedRouter = true;
                    receivedCommand = command;
                }
            }

            router.CommandIssued += Handler;
            try
            {
                var payload = "{\n" +
                              "  \"commandId\": \"unity-ws-verifier-command\",\n" +
                              "  \"command\": \"PlayNodeDutyCard\",\n" +
                              "  \"targetId\": \"hapa-telemetry-node\",\n" +
                              "  \"cardId\": \"websocket-node-duty-pulse\",\n" +
                              "  \"socketId\": \"node-control-healthpatrol\",\n" +
                              "  \"provenance\": \"Unity verifier WebSocket bridge command. Safe visual path only.\"\n" +
                              "}\n";
                var accepted = bridge.ProcessCommandJsonNow(payload);
                if (!accepted || !bridge.LastCommandAccepted)
                {
                    failures.Add("HapaWebSocketCommandBridge did not accept verifier command JSON.");
                    return false;
                }

                if (!reachedRouter || receivedCommand.type != HapaCommandType.PlayNodeDutyCard)
                {
                    failures.Add("HapaWebSocketCommandBridge command did not reach HapaInputRouter as a WebSocket PlayNodeDutyCard.");
                    return false;
                }

                return true;
            }
            finally
            {
                router.CommandIssued -= Handler;
            }
        }

        private static bool VerifyWebSocketOverwatchFilterCommand(
            HapaInputRouter router,
            HapaWebSocketCommandBridge bridge,
            HapaNodeControlTelemetry telemetry,
            List<string> failures)
        {
            if (router == null || bridge == null || telemetry == null)
            {
                failures.Add("WebSocket Overwatch filter command check is missing router, bridge, or telemetry.");
                return false;
            }

            if (!TryResolvePrimaryFilter(telemetry, out var filterKind, out var filterValue))
            {
                failures.Add("WebSocket Overwatch filter command check could not resolve a usable primary event filter.");
                return false;
            }

            var reachedRouter = false;
            HapaCommand receivedCommand = default;
            void Handler(HapaCommand command)
            {
                if (command.source == HapaCommandSource.WebSocketBridge)
                {
                    reachedRouter = true;
                    receivedCommand = command;
                }
            }

            router.CommandIssued += Handler;
            try
            {
                telemetry.ClearOverwatchFilter();
                var payload = "{\n" +
                              "  \"commandId\": \"unity-ws-overwatch-filter-command\",\n" +
                              "  \"command\": \"ApplyOverwatchFilter\",\n" +
                              "  \"targetId\": \"" + ResolveTelemetryTargetId(telemetry) + "\",\n" +
                              "  \"filterKind\": \"" + EscapeJson(filterKind) + "\",\n" +
                              "  \"filterValue\": \"" + EscapeJson(filterValue) + "\",\n" +
                              "  \"provenance\": \"Unity verifier WebSocket Overwatch filter command. Read-only board view only.\"\n" +
                              "}\n";
                var accepted = bridge.ProcessCommandJsonNow(payload);
                var matched = telemetry.HasActiveOverwatchFilter &&
                              telemetry.FilteredOverwatchEventCount > 0 &&
                              telemetry.PrimaryOverwatchEvent != null;

                telemetry.ClearOverwatchFilter();
                if (!accepted || !bridge.LastCommandAccepted)
                {
                    failures.Add("HapaWebSocketCommandBridge did not accept verifier Overwatch filter command JSON.");
                    return false;
                }

                if (!reachedRouter || receivedCommand.type != HapaCommandType.ApplyOverwatchFilter)
                {
                    failures.Add("HapaWebSocketCommandBridge command did not reach HapaInputRouter as a WebSocket ApplyOverwatchFilter.");
                    return false;
                }

                if (!matched)
                {
                    failures.Add("HapaWebSocketCommandBridge ApplyOverwatchFilter did not update the telemetry event filter.");
                    return false;
                }

                return true;
            }
            finally
            {
                router.CommandIssued -= Handler;
            }
        }

        private static string Json(List<string> failures, string extra)
        {
            return "{" + extra + ",\"failures\":[" + string.Join(",", failures.ConvertAll(Quote)) + "]}";
        }

        private static string EscapeJson(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string Quote(string value)
        {
            return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }

        private struct FleetVisibilitySummary
        {
            public int visibleShips;
            public int visibleLabels;
            public int shipsClearOfDemoUi;
            public float closestViewportPair;
        }

        private struct CanonSceneSummary
        {
            public int blackHoles;
            public int stations;
            public bool hasArtifact;
            public bool hasArtifactLight;
            public bool hasEpicClock;
            public bool hasEpicClockData;
            public float epicClockProgress;
            public int tensionLines;
            public int stationOrbitArcs;
            public int clarityLabels;
            public int clockTicks;
            public bool hasClockNeedle;
            public int artifactClaimMarkers;
        }

        private struct DocsViewerSmokeSummary
        {
            public bool present;
            public int documentCount;
            public int presentDocuments;
            public bool hasReadme;
            public bool hasAgents;
            public bool hasTesting;
            public bool hasFeatureParity;
            public bool rendersPrimaryDocs;
            public bool sanitizesMarkdown;
            public bool executesHtml;
            public bool rawCopyAvailable;
            public bool sourcePathVisible;
            public bool primaryShellVisible;
            public string activeDocumentLabel;
            public string activeDocumentSourcePath;
        }

        private struct DemoScenePolishSmokeSummary
        {
            public bool present;
            public bool applied;
            public int runtimeLights;
            public int routeMarkers;
            public int cameraWaypoints;
            public int statusAnchors;
            public bool rcRouteOnly;
        }

        private struct BuildRecipeValidationSmokeSummary
        {
            public int recipes;
            public int valid;
            public int invalid;
            public int errors;
            public int warnings;
            public int modulesAvailable;
            public int modulesWithPlacementHints;
            public int modulesWithScaleRanges;
            public int modulesWithSymmetryHints;
            public int modulesWithCostBands;
            public int modulesWithNodeRoles;
            public int modulesWithVariantDestinations;
            public int moduleMetadataErrors;
            public int moduleMetadataWarnings;
            public bool prefabWritesEnabled;
            public bool sceneMutationEnabled;
        }

        private struct BuildRecipePreviewSmokeSummary
        {
            public int previews;
            public int previewModules;
            public int rejected;
            public int rejectionNotices;
            public int markers;
            public int promotionEligible;
            public int promotionDisabled;
            public int promotionGateMarkers;
            public bool mutationDisabled;
        }

        private struct BuildRecipePromotionSmokeSummary
        {
            public bool loaded;
            public bool safeMode;
            public bool requiresHumanConfirmation;
            public bool promotionEnabledFlag;
            public int reviewEntries;
            public int humanConfirmationRequired;
            public int promotionEnabledCount;
            public bool mutationDisabled;
            public int markerProtocolMatches;
            public int markerConfirmations;
            public int markerConfirmationPhrases;
        }

        private struct BuildRecipePromotionDryRunSmokeSummary
        {
            public bool loaded;
            public bool safeMode;
            public bool proposalOnly;
            public bool dryRunOnly;
            public bool promotionDisabled;
            public int commandAttempts;
            public bool missingConfirmationRefused;
            public bool wrongConfirmationRefused;
            public int acceptedDryRuns;
            public int proposedChanges;
            public bool mutationDisabled;
            public bool boardEventProposalReady;
        }

        private struct BuildRecipeReviewConsoleSmokeSummary
        {
            public bool present;
            public bool ready;
            public int previewCards;
            public int invalidRecipes;
            public int invalidErrors;
            public bool selectedHasHash;
            public bool selectedHasSourceCards;
            public bool requiresConfirmation;
            public bool promotionDisabled;
            public bool rejectionDetailVisible;
            public int selectablePreviews;
            public bool selectionChanged;
        }

        private struct GameMatchLayerSmokeSummary
        {
            public bool loaded;
            public bool safeMode;
            public bool canonMutationDisabled;
            public int resourceCount;
            public int ruleCount;
            public int proposalCount;
            public int proposalTaskTemplates;
            public bool requiredResourcesPresent;
            public bool proposalCostsComplete;
            public bool directMutationDisabled;
            public bool promotionProtocolReferenced;
        }

        private struct PlayableMatchLoopV3SmokeSummary
        {
            public bool loaded;
            public int choiceCount;
            public int visibleChoices;
            public int visibleResourceFeedback;
            public int visibleOrbitFeedback;
            public int choicesWithCompleteFeedback;
            public bool proposalOnly;
            public bool reviewPaused;
            public bool canonArtifactOwnershipMutationDisabled;
            public bool canonFleetMutationDisabled;
            public bool runtimeMutationSafe;
        }

        private struct CrewDutyReplaySmokeSummary
        {
            public int nodes;
            public int ships;
            public int safeReplayShips;
            public int crewSlots;
            public int assignedDuties;
            public int replayEvents;
            public int mappedBoardTasks;
            public int identityRecords;
            public int humanIdentityRecords;
            public int avatarIdentityRecords;
            public int agentIdentityRecords;
            public int cronIdentityRecords;
            public int serviceDutyIdentityRecords;
            public int placeholderIdentityRecords;
            public int authorityDisabledRecords;
            public int timelinePanelShips;
            public int timelinePanels;
            public int timelineItems;
            public int timelineEvidenceItems;
            public int timelineTruthStatusItems;
            public int timelineVisualOnlyPanelShips;
            public bool safeReplayOnly;
        }
    }
}
