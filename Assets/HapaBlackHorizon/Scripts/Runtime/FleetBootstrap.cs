using System.Collections.Generic;
using HapaBlackHorizon.Interaction;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class FleetBootstrap : MonoBehaviour
    {
        private const string StagingRootName = "BH_BlackHorizon_Staging";
        private const string FleetRootName = "BH_FleetRoot_SpawnedShips";
        private const string OrbitLaneRootName = "BH_OrbitLanes_BlueManifest";
        private const string CanonBlackHolePrefix = "BH_CanonBlackHole_";
        private const string CanonStationPrefix = "BH_CanonStation_";
        private const string CanonClarityLabelPrefix = "BH_CanonLabel_";
        private const string CanonArtifactName = "BH_CentralAlienArtifact_Contested";
        private const string CanonEpicClockName = "BH_EpicClock_OrbitProgress";

        [SerializeField] private FleetManifestLoader manifestLoader;
        [SerializeField] private NodeRuntimeStateLoader runtimeStateLoader;
        [SerializeField] private RoomPanelManifestLoader roomPanelManifestLoader;
        [SerializeField] private OverwatchEventLogLoader overwatchEventLogLoader;
        [SerializeField] private OrbitEpicClockLoader orbitEpicClockLoader;
        [SerializeField] private BuildRecipeValidationLoader buildRecipeValidationLoader;
        [SerializeField] private BuildRecipePromotionProtocolLoader buildRecipePromotionProtocolLoader;
        [SerializeField] private BuildRecipePromotionDryRunLoader buildRecipePromotionDryRunLoader;
        [SerializeField] private BuildRecipePreviewAssembler buildRecipePreviewAssembler;
        [SerializeField] private GameMatchLayerLoader gameMatchLayerLoader;
        [SerializeField] private PlayableMatchLoopV3Controller playableMatchLoopV3Controller;
        [SerializeField] private CrewDutyReplayLoader crewDutyReplayLoader;
        [SerializeField] private UnityGeneratedDataHubLoader unityGeneratedDataHubLoader;
        [SerializeField] private Phase12ShipParityLoader phase12ShipParityLoader;
        [SerializeField] private Phase13BrowserPilotPresenterPlanLoader phase13BrowserPilotPresenterPlanLoader;
        [SerializeField] private Phase13BrowserPilotPresenterRoot phase13BrowserPilotPresenterRoot;
        [SerializeField] private HapaDemoScenePolishController demoScenePolishController;
        [SerializeField] private ShipSelectionController selectionController;
        [SerializeField] private RepoStateHud repoStateHud;
        [SerializeField] private UnityDataHubOperatorHud dataHubOperatorHud;
        [SerializeField] private Phase12ShipParityHud phase12ShipParityHud;
        [SerializeField] private HapaDocsViewerHud docsViewerHud;
        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private HapaPhoneDeckBridge phoneDeckBridge;
        [SerializeField] private HapaWebSocketCommandBridge webSocketCommandBridge;
        [SerializeField] private HapaShipInteriorNavigator interiorNavigator;
        [SerializeField] private HapaGravityBoundaryController gravityBoundaryController;
        [SerializeField] private Transform orbitCenter;
        [SerializeField] private bool spawnOnStart = true;
        [SerializeField] private bool clearExistingOnSpawn = true;
        [SerializeField] private bool spawnBrowserPilotPresenters = true;
        [SerializeField] private float laneHeight = 2.5f;
        [SerializeField] private float fleetScale = 1.15f;
        [SerializeField] private bool positionCameraOnSpawn = true;
        [SerializeField] private Vector3 startupCameraOffset = new Vector3(0f, 125f, -260f);
        [SerializeField] private Vector3 startupLookOffset = new Vector3(0f, 1.8f, 0f);

        private readonly List<NodeShipView> spawnedShips = new List<NodeShipView>();
        private Transform fleetRoot;
        private Transform stagingRoot;

        public IReadOnlyList<NodeShipView> SpawnedShips => spawnedShips;

        private void Start()
        {
            if (spawnOnStart)
            {
                BuildFleet();
            }
        }

        [ContextMenu("Build Fleet From Manifest")]
        public void BuildFleet()
        {
            ResolveSceneReferences();

            var manifest = manifestLoader.LoadManifest();
            var runtimeState = runtimeStateLoader != null ? runtimeStateLoader.LoadRuntimeState() : null;
            var roomPanelManifest = roomPanelManifestLoader != null ? roomPanelManifestLoader.LoadRoomPanelManifest() : null;
            var overwatchEvents = overwatchEventLogLoader != null ? overwatchEventLogLoader.LoadEventLog() : null;
            var orbitEpicClock = orbitEpicClockLoader != null ? orbitEpicClockLoader.LoadClock() : null;
            var buildRecipeReport = buildRecipeValidationLoader?.LoadReport();
            var buildRecipePromotionProtocol = buildRecipePromotionProtocolLoader?.LoadProtocol();
            buildRecipePromotionDryRunLoader?.LoadDryRun();
            gameMatchLayerLoader?.LoadLayer();
            var crewDutyReplay = crewDutyReplayLoader != null ? crewDutyReplayLoader.LoadReplay() : null;
            unityGeneratedDataHubLoader?.LoadDataHub();
            phase12ShipParityLoader?.LoadParity();
            phase13BrowserPilotPresenterPlanLoader?.LoadPlan();
            repoStateHud?.SetManifest(manifest, manifestLoader.LoadedManifestPath, manifestLoader.LoadedTemporaryManifest);
            dataHubOperatorHud?.Configure(unityGeneratedDataHubLoader, selectionController);
            phase12ShipParityHud?.Configure(phase12ShipParityLoader, selectionController);
            docsViewerHud?.Configure();

            EnsureStaging(manifest, orbitEpicClock);
            playableMatchLoopV3Controller?.Configure(stagingRoot, orbitCenter);
            buildRecipePreviewAssembler?.BuildPreviews(buildRecipeReport, stagingRoot, buildRecipePromotionProtocol);
            gravityBoundaryController?.Configure(orbitCenter, interiorNavigator, inputRouter);
            phoneDeckBridge?.Configure(inputRouter);
            webSocketCommandBridge?.Configure(inputRouter);

            if (clearExistingOnSpawn)
            {
                ClearFleet();
            }

            if (fleetRoot == null)
            {
                fleetRoot = new GameObject(FleetRootName).transform;
                fleetRoot.SetParent(transform, false);
            }

            spawnedShips.Clear();
            var nodes = manifest.nodes ?? System.Array.Empty<FleetNode>();

            for (var i = 0; i < nodes.Length; i++)
            {
                var node = nodes[i];
                var shipObject = new GameObject("Ship_" + SanitizeName(node.DisplayLabel));
                shipObject.transform.SetParent(fleetRoot, false);
                shipObject.transform.localScale = Vector3.one * fleetScale;

                var shipView = shipObject.AddComponent<NodeShipView>();
                shipView.Initialize(node);
                var nodeRuntimeState = runtimeState?.FindNode(node.id);
                shipView.SetRuntimeState(nodeRuntimeState);

                var nodeTelemetry = shipObject.AddComponent<HapaNodeControlTelemetry>();
                nodeTelemetry.Configure(
                    shipView,
                    inputRouter,
                    nodeRuntimeState,
                    roomPanelManifest?.FindPreset(node.nodeType),
                    overwatchEvents?.FindRecentEvents(new OverwatchEventFilter
                    {
                        nodeId = node.id,
                        maxCount = 6,
                        includeProjectFallback = true
                    }),
                    crewDutyReplay?.FindNode(node.id));

                var orbit = shipObject.AddComponent<OrbitDriver>();
                orbit.Configure(orbitCenter, node.orbit, laneHeight);

                spawnedShips.Add(shipView);
            }

            var interactiveShips = new List<NodeShipView>(spawnedShips);
            if (spawnBrowserPilotPresenters && phase13BrowserPilotPresenterRoot != null)
            {
                phase13BrowserPilotPresenterRoot.Configure(
                    phase13BrowserPilotPresenterPlanLoader,
                    phase12ShipParityLoader,
                    inputRouter,
                    selectionController,
                    fleetRoot,
                    orbitCenter);

                var presenters = phase13BrowserPilotPresenterRoot.PresenterShips;
                for (var i = 0; i < presenters.Count; i++)
                {
                    if (presenters[i] != null)
                    {
                        interactiveShips.Add(presenters[i]);
                    }
                }
            }
            else
            {
                phase13BrowserPilotPresenterRoot?.ClearPresenters();
            }

            selectionController?.RegisterShips(interactiveShips);

            if (spawnedShips.Count > 0)
            {
                PositionStartupCamera();
                selectionController?.Select(spawnedShips[0]);
                inputRouter?.RefreshShipsFromScene();
                gravityBoundaryController?.Configure(orbitCenter, interiorNavigator, inputRouter);
                demoScenePolishController?.Configure(stagingRoot, orbitCenter, spawnedShips);
            }
        }

        private void ResolveSceneReferences()
        {
            if (manifestLoader == null)
            {
                manifestLoader = GetComponent<FleetManifestLoader>();
                if (manifestLoader == null)
                {
                    manifestLoader = gameObject.AddComponent<FleetManifestLoader>();
                }
            }

            if (runtimeStateLoader == null)
            {
                runtimeStateLoader = GetComponent<NodeRuntimeStateLoader>();
                if (runtimeStateLoader == null)
                {
                    runtimeStateLoader = gameObject.AddComponent<NodeRuntimeStateLoader>();
                }
            }

            if (roomPanelManifestLoader == null)
            {
                roomPanelManifestLoader = GetComponent<RoomPanelManifestLoader>();
                if (roomPanelManifestLoader == null)
                {
                    roomPanelManifestLoader = gameObject.AddComponent<RoomPanelManifestLoader>();
                }
            }

            if (overwatchEventLogLoader == null)
            {
                overwatchEventLogLoader = GetComponent<OverwatchEventLogLoader>();
                if (overwatchEventLogLoader == null)
                {
                    overwatchEventLogLoader = gameObject.AddComponent<OverwatchEventLogLoader>();
                }
            }

            if (orbitEpicClockLoader == null)
            {
                orbitEpicClockLoader = GetComponent<OrbitEpicClockLoader>();
                if (orbitEpicClockLoader == null)
                {
                    orbitEpicClockLoader = gameObject.AddComponent<OrbitEpicClockLoader>();
                }
            }

            if (buildRecipeValidationLoader == null)
            {
                buildRecipeValidationLoader = GetComponent<BuildRecipeValidationLoader>();
                if (buildRecipeValidationLoader == null)
                {
                    buildRecipeValidationLoader = gameObject.AddComponent<BuildRecipeValidationLoader>();
                }
            }

            if (buildRecipePromotionProtocolLoader == null)
            {
                buildRecipePromotionProtocolLoader = GetComponent<BuildRecipePromotionProtocolLoader>();
                if (buildRecipePromotionProtocolLoader == null)
                {
                    buildRecipePromotionProtocolLoader = gameObject.AddComponent<BuildRecipePromotionProtocolLoader>();
                }
            }

            if (buildRecipePromotionDryRunLoader == null)
            {
                buildRecipePromotionDryRunLoader = GetComponent<BuildRecipePromotionDryRunLoader>();
                if (buildRecipePromotionDryRunLoader == null)
                {
                    buildRecipePromotionDryRunLoader = gameObject.AddComponent<BuildRecipePromotionDryRunLoader>();
                }
            }

            if (buildRecipePreviewAssembler == null)
            {
                buildRecipePreviewAssembler = GetComponent<BuildRecipePreviewAssembler>();
                if (buildRecipePreviewAssembler == null)
                {
                    buildRecipePreviewAssembler = gameObject.AddComponent<BuildRecipePreviewAssembler>();
                }
            }

            if (gameMatchLayerLoader == null)
            {
                gameMatchLayerLoader = GetComponent<GameMatchLayerLoader>();
                if (gameMatchLayerLoader == null)
                {
                    gameMatchLayerLoader = gameObject.AddComponent<GameMatchLayerLoader>();
                }
            }

            if (playableMatchLoopV3Controller == null)
            {
                playableMatchLoopV3Controller = GetComponent<PlayableMatchLoopV3Controller>();
                if (playableMatchLoopV3Controller == null)
                {
                    playableMatchLoopV3Controller = gameObject.AddComponent<PlayableMatchLoopV3Controller>();
                }
            }

            if (crewDutyReplayLoader == null)
            {
                crewDutyReplayLoader = GetComponent<CrewDutyReplayLoader>();
                if (crewDutyReplayLoader == null)
                {
                    crewDutyReplayLoader = gameObject.AddComponent<CrewDutyReplayLoader>();
                }
            }

            if (selectionController == null)
            {
                selectionController = Object.FindAnyObjectByType<ShipSelectionController>();
            }

            if (repoStateHud == null)
            {
                repoStateHud = Object.FindAnyObjectByType<RepoStateHud>();
            }

            if (unityGeneratedDataHubLoader == null)
            {
                unityGeneratedDataHubLoader = GetComponent<UnityGeneratedDataHubLoader>();
                if (unityGeneratedDataHubLoader == null)
                {
                    unityGeneratedDataHubLoader = gameObject.AddComponent<UnityGeneratedDataHubLoader>();
                }
            }

            if (phase12ShipParityLoader == null)
            {
                phase12ShipParityLoader = GetComponent<Phase12ShipParityLoader>();
                if (phase12ShipParityLoader == null)
                {
                    phase12ShipParityLoader = gameObject.AddComponent<Phase12ShipParityLoader>();
                }
            }

            if (phase13BrowserPilotPresenterPlanLoader == null)
            {
                phase13BrowserPilotPresenterPlanLoader = GetComponent<Phase13BrowserPilotPresenterPlanLoader>();
                if (phase13BrowserPilotPresenterPlanLoader == null)
                {
                    phase13BrowserPilotPresenterPlanLoader = gameObject.AddComponent<Phase13BrowserPilotPresenterPlanLoader>();
                }
            }

            if (phase13BrowserPilotPresenterRoot == null)
            {
                phase13BrowserPilotPresenterRoot = GetComponent<Phase13BrowserPilotPresenterRoot>();
                if (phase13BrowserPilotPresenterRoot == null)
                {
                    phase13BrowserPilotPresenterRoot = gameObject.AddComponent<Phase13BrowserPilotPresenterRoot>();
                }
            }

            if (demoScenePolishController == null)
            {
                demoScenePolishController = GetComponent<HapaDemoScenePolishController>();
                if (demoScenePolishController == null)
                {
                    demoScenePolishController = gameObject.AddComponent<HapaDemoScenePolishController>();
                }
            }

            if (dataHubOperatorHud == null)
            {
                dataHubOperatorHud = Object.FindAnyObjectByType<UnityDataHubOperatorHud>();
            }

            if (dataHubOperatorHud == null)
            {
                dataHubOperatorHud = gameObject.AddComponent<UnityDataHubOperatorHud>();
            }

            if (phase12ShipParityHud == null)
            {
                phase12ShipParityHud = Object.FindAnyObjectByType<Phase12ShipParityHud>();
            }

            if (phase12ShipParityHud == null)
            {
                phase12ShipParityHud = gameObject.AddComponent<Phase12ShipParityHud>();
            }

            if (docsViewerHud == null)
            {
                docsViewerHud = Object.FindAnyObjectByType<HapaDocsViewerHud>();
            }

            if (docsViewerHud == null)
            {
                docsViewerHud = gameObject.AddComponent<HapaDocsViewerHud>();
            }

            if (inputRouter == null)
            {
                inputRouter = Object.FindAnyObjectByType<HapaInputRouter>();
            }

            if (phoneDeckBridge == null)
            {
                phoneDeckBridge = Object.FindAnyObjectByType<HapaPhoneDeckBridge>();
            }

            if (phoneDeckBridge == null)
            {
                phoneDeckBridge = gameObject.AddComponent<HapaPhoneDeckBridge>();
            }

            if (webSocketCommandBridge == null)
            {
                webSocketCommandBridge = Object.FindAnyObjectByType<HapaWebSocketCommandBridge>();
            }

            if (webSocketCommandBridge == null)
            {
                webSocketCommandBridge = gameObject.AddComponent<HapaWebSocketCommandBridge>();
            }

            if (interiorNavigator == null)
            {
                interiorNavigator = Object.FindAnyObjectByType<HapaShipInteriorNavigator>();
            }

            if (interiorNavigator == null)
            {
                interiorNavigator = gameObject.AddComponent<HapaShipInteriorNavigator>();
            }

            interiorNavigator.Configure(inputRouter, selectionController);

            if (gravityBoundaryController == null)
            {
                gravityBoundaryController = Object.FindAnyObjectByType<HapaGravityBoundaryController>();
            }

            if (gravityBoundaryController == null)
            {
                gravityBoundaryController = gameObject.AddComponent<HapaGravityBoundaryController>();
            }
        }

        private void EnsureStaging(FleetManifest manifest, OrbitEpicClockDocument orbitEpicClock)
        {
            DestroyChild(StagingRootName);

            stagingRoot = new GameObject(StagingRootName).transform;
            stagingRoot.SetParent(transform, false);

            orbitCenter = CreateCanonArtifact(stagingRoot);
            CreateTwinBlackHoles(stagingRoot, out var operationsBlackHole, out var archiveBlackHole);
            CreateArtifactTensionLine("Operations Tension Beam", new Vector3(-24f, 0.35f, 0f), Vector3.zero, new Color(0.08f, 0.9f, 1f));
            CreateArtifactTensionLine("Archive Tension Beam", new Vector3(24f, 0.35f, 0f), Vector3.zero, new Color(1f, 0.68f, 0.18f));
            CreateOrbitLanes(stagingRoot, manifest);
            CreateStationPrototype("Operations Garden Station", new Vector3(-48f, 3f, -32f), new Color(0.1f, 0.8f, 1f));
            CreateStationPrototype("Archive Garden Station", new Vector3(52f, 3.8f, 34f), new Color(1f, 0.72f, 0.22f));
            CreateStationOrbitArc("Operations Station Orbit", new Vector3(-24f, 0f, 0f), 40f, new Color(0.08f, 0.85f, 1f, 1f));
            CreateStationOrbitArc("Archive Station Orbit", new Vector3(24f, 0f, 0f), 44f, new Color(1f, 0.7f, 0.22f, 1f));
            var claimMarkers = CreateArtifactClaimMarkers(stagingRoot);
            var epicClockLabel = CreateEpicClock(stagingRoot, out var epicClockNeedle);
            var pulse = stagingRoot.gameObject.AddComponent<HapaCanonScenePulse>();
            pulse.Configure(
                orbitCenter,
                orbitCenter.Find("BH_Artifact_StateRing"),
                operationsBlackHole,
                archiveBlackHole,
                epicClockLabel,
                240f,
                orbitEpicClock,
                epicClockNeedle,
                claimMarkers);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.055f, 0.065f, 0.105f);
        }

        private void PositionStartupCamera()
        {
            if (!positionCameraOnSpawn || selectionController == null)
            {
                return;
            }

            var center = orbitCenter != null ? orbitCenter.position : Vector3.zero;
            var offset = startupCameraOffset;
            offset.y = Mathf.Max(offset.y, 125f);
            offset.z = Mathf.Min(offset.z, -260f);
            selectionController.SetCameraPose(center + offset, center + startupLookOffset);
        }

        private Transform CreateCanonArtifact(Transform parent)
        {
            var root = new GameObject(CanonArtifactName);
            root.transform.SetParent(parent, false);

            var core = CreateOctahedron("BH_Artifact_Core", 4.6f, CreateMaterial("Alien Artifact Core", new Color(0.7f, 0.92f, 1f), 0.5f, 0.8f, new Color(0.18f, 0.95f, 1f) * 1.9f));
            core.transform.SetParent(root.transform, false);
            core.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);

            var inner = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            inner.name = "BH_Artifact_InnerStar";
            inner.transform.SetParent(root.transform, false);
            inner.transform.localScale = new Vector3(1.45f, 1.45f, 1.45f);
            AssignMaterial(inner, CreateMaterial("Alien Artifact Inner Star", new Color(1f, 0.96f, 0.72f), 0f, 0.25f, new Color(1f, 0.72f, 0.25f) * 2.2f));

            var ringObject = new GameObject("BH_Artifact_StateRing");
            ringObject.transform.SetParent(root.transform, false);
            ringObject.transform.localRotation = Quaternion.Euler(72f, 0f, 0f);
            var ring = ringObject.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = 96;
            ring.widthMultiplier = 0.09f;
            ring.sharedMaterial = CreateMaterial("Alien Artifact State Ring", new Color(0.08f, 0.9f, 1f), 0f, 0.15f, new Color(0.08f, 0.9f, 1f) * 1.6f);
            for (var i = 0; i < ring.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / ring.positionCount;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * 7.2f, 0f, Mathf.Sin(angle) * 7.2f));
            }

            var pointLight = root.AddComponent<Light>();
            pointLight.type = LightType.Point;
            pointLight.color = new Color(0.22f, 0.82f, 1f);
            pointLight.intensity = 4.2f;
            pointLight.range = 78f;
            pointLight.shadows = LightShadows.None;

            CreateCanonLabel(root.transform, "Alien Artifact", "ALIEN ARTIFACT\ncontested core", new Vector3(0f, 8.8f, 0f), new Color(0.78f, 0.96f, 1f), 0.082f);
            return root.transform;
        }

        private void CreateTwinBlackHoles(Transform parent, out Transform operationsBlackHole, out Transform archiveBlackHole)
        {
            operationsBlackHole = CreateBlackHole(parent, "Operations Singularity", new Vector3(-24f, 0f, 0f), new Color(0.04f, 0.95f, 1f));
            archiveBlackHole = CreateBlackHole(parent, "Archive Singularity", new Vector3(24f, 0f, 0f), new Color(1f, 0.68f, 0.16f));
        }

        private Transform CreateBlackHole(Transform parent, string label, Vector3 localPosition, Color accent)
        {
            var root = new GameObject(CanonBlackHolePrefix + SanitizeName(label));
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPosition;

            var horizon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            horizon.name = "BH_EventHorizon";
            horizon.transform.SetParent(root.transform, false);
            horizon.transform.localScale = new Vector3(8.8f, 8.8f, 8.8f);
            AssignMaterial(horizon, CreateMaterial(label + " Event Horizon", new Color(0.002f, 0.002f, 0.008f), 0.9f, 0.92f, Color.black));

            CreateDisc(root.transform, "BH_AccretionDisc_Primary", 10.8f, 0.16f, Quaternion.Euler(8f, 0f, 0f), accent);
            CreateDisc(root.transform, "BH_AccretionDisc_Offset", 13.2f, 0.08f, Quaternion.Euler(-12f, 0f, 0f), accent * 0.75f);

            var lens = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lens.name = "BH_LensingHalo";
            lens.transform.SetParent(root.transform, false);
            lens.transform.localScale = new Vector3(11f, 0.22f, 11f);
            AssignMaterial(lens, CreateMaterial(label + " Lensing Halo", accent * 0.2f, 0f, 0.15f, accent * 0.65f));

            var light = root.gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = accent;
            light.intensity = 2.35f;
            light.range = 58f;
            light.shadows = LightShadows.None;

            CreateCanonLabel(root.transform, label, label.ToUpperInvariant() + "\ntime-dilation well", new Vector3(0f, 12.2f, 0f), accent, 0.075f);
            return root.transform;
        }

        private void CreateDisc(Transform parent, string name, float radius, float width, Quaternion localRotation, Color color)
        {
            var discObject = new GameObject(name);
            discObject.transform.SetParent(parent, false);
            discObject.transform.localRotation = localRotation;

            var line = discObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 144;
            line.widthMultiplier = width;
            line.sharedMaterial = CreateMaterial(name, color, 0f, 0.2f, color * 1.25f);
            for (var i = 0; i < line.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius * 0.72f));
            }
        }

        private void CreateOrbitLanes(Transform parent, FleetManifest manifest)
        {
            var laneRoot = new GameObject(OrbitLaneRootName).transform;
            laneRoot.SetParent(parent, false);

            var radii = new SortedSet<float>();
            foreach (var node in manifest.nodes ?? System.Array.Empty<FleetNode>())
            {
                if (node?.orbit != null)
                {
                    radii.Add(Mathf.Max(1f, node.orbit.radius));
                }
            }

            foreach (var radius in radii)
            {
                CreateOrbitLane(laneRoot, radius);
            }
        }

        private void CreateOrbitLane(Transform parent, float radius)
        {
            var lane = new GameObject("BH_OrbitLane_R" + radius.ToString("0.0"));
            lane.transform.SetParent(parent, false);

            var line = lane.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 160;
            line.widthMultiplier = 0.035f;
            line.sharedMaterial = CreateMaterial("Orbit Lane", new Color(0.06f, 0.5f, 0.75f), 0f, 0.15f, new Color(0.02f, 0.22f, 0.32f));

            for (var i = 0; i < line.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }
        }

        private Transform CreateStationPrototype(string stationName, Vector3 localPosition, Color color)
        {
            var root = new GameObject(CanonStationPrefix + SanitizeName(stationName)).transform;
            root.SetParent(stagingRoot, false);
            root.localPosition = localPosition;

            var hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "BH_StationHub";
            hub.transform.SetParent(root, false);
            hub.transform.localScale = new Vector3(4.8f, 0.52f, 4.8f);
            AssignMaterial(hub, CreateMaterial(stationName + " Hub", new Color(0.065f, 0.075f, 0.09f), 0.35f, 0.72f, color * 0.35f));

            var ring = new GameObject("BH_StationDockingRing");
            ring.transform.SetParent(root, false);
            var line = ring.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 96;
            line.widthMultiplier = 0.08f;
            line.sharedMaterial = CreateMaterial(stationName + " Docking Ring", color, 0f, 0.24f, color);
            for (var i = 0; i < line.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * 6.4f, 0.35f, Mathf.Sin(angle) * 6.4f));
            }

            for (var i = 0; i < 4; i++)
            {
                var angle = Mathf.PI * 0.5f * i;
                var arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
                arm.name = "BH_StationSpoke_" + i.ToString("00");
                arm.transform.SetParent(root, false);
                arm.transform.localPosition = new Vector3(Mathf.Cos(angle) * 3.2f, 0.2f, Mathf.Sin(angle) * 3.2f);
                arm.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                arm.transform.localScale = new Vector3(3.8f, 0.28f, 0.42f);
                AssignMaterial(arm, CreateMaterial(stationName + " Spoke", new Color(0.08f, 0.095f, 0.12f), 0.45f, 0.68f, color * 0.18f));
            }

            var mast = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mast.name = "BH_StationCommandMast";
            mast.transform.SetParent(root, false);
            mast.transform.localPosition = new Vector3(0f, 3.4f, 0f);
            mast.transform.localScale = new Vector3(0.42f, 6.4f, 0.42f);
            AssignMaterial(mast, CreateMaterial(stationName + " Command Mast", color, 0f, 0.2f, color));

            CreateCanonLabel(root, stationName, stationName + "\nproto-station", new Vector3(0f, 7.2f, 0f), color, 0.08f);

            return root;
        }

        private void CreateStationOrbitArc(string arcName, Vector3 localCenter, float radius, Color color)
        {
            var arcObject = new GameObject("BH_CanonOrbitArc_" + SanitizeName(arcName));
            arcObject.transform.SetParent(stagingRoot, false);
            arcObject.transform.localPosition = localCenter;

            var line = arcObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 160;
            line.widthMultiplier = 0.05f;
            line.sharedMaterial = CreateMaterial(arcName, color, 0f, 0.2f, color * 0.75f);
            for (var i = 0; i < line.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, -0.15f, Mathf.Sin(angle) * radius));
            }
        }

        private Transform[] CreateArtifactClaimMarkers(Transform parent)
        {
            var operations = CreateArtifactClaimMarker(parent, "Operations Claim", new Vector3(-10.8f, 0.65f, -5.8f), new Color(0.08f, 0.9f, 1f), "OPS CLAIM");
            var archive = CreateArtifactClaimMarker(parent, "Archive Claim", new Vector3(10.8f, 0.65f, 5.8f), new Color(1f, 0.68f, 0.16f), "ARCHIVE CLAIM");
            return new[] { operations, archive };
        }

        private Transform CreateArtifactClaimMarker(Transform parent, string markerName, Vector3 localPosition, Color color, string labelText)
        {
            var root = new GameObject("BH_ArtifactClaimMarker_" + SanitizeName(markerName)).transform;
            root.SetParent(parent, false);
            root.localPosition = localPosition;

            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "BH_ArtifactClaimBeacon";
            marker.transform.SetParent(root, false);
            marker.transform.localScale = new Vector3(0.65f, 1.8f, 0.65f);
            AssignMaterial(marker, CreateMaterial(markerName + " Beacon", color, 0.18f, 0.35f, color * 1.8f));

            var cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cap.name = "BH_ArtifactClaimPulse";
            cap.transform.SetParent(root, false);
            cap.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            cap.transform.localScale = new Vector3(1.1f, 0.32f, 1.1f);
            AssignMaterial(cap, CreateMaterial(markerName + " Pulse", color * 0.8f, 0f, 0.2f, color * 2.4f));

            CreateCanonLabel(root, markerName, labelText + "\nclaim window", new Vector3(0f, 3.4f, 0f), color, 0.06f);
            return root;
        }

        private TextMesh CreateEpicClock(Transform parent, out Transform epicClockNeedle)
        {
            var root = new GameObject(CanonEpicClockName);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 10.5f, -9f);
            root.transform.localRotation = Quaternion.Euler(62f, 0f, 0f);

            var clockRing = root.AddComponent<LineRenderer>();
            clockRing.useWorldSpace = false;
            clockRing.loop = true;
            clockRing.positionCount = 96;
            clockRing.widthMultiplier = 0.055f;
            clockRing.sharedMaterial = CreateMaterial("Epic Clock Ring", new Color(0.28f, 0.95f, 1f), 0f, 0.18f, new Color(0.12f, 0.8f, 1f));
            for (var i = 0; i < clockRing.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / clockRing.positionCount;
                clockRing.SetPosition(i, new Vector3(Mathf.Cos(angle) * 6.2f, Mathf.Sin(angle) * 6.2f, 0f));
            }

            var tickMaterial = CreateMaterial("Epic Clock Tick", new Color(0.74f, 0.94f, 1f), 0f, 0.18f, new Color(0.18f, 0.82f, 1f) * 1.1f);
            for (var i = 0; i < 12; i++)
            {
                var angle = Mathf.PI * 2f * i / 12f;
                var tick = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tick.name = "BH_EpicClockTick_" + i.ToString("00");
                tick.transform.SetParent(root.transform, false);
                tick.transform.localPosition = new Vector3(Mathf.Cos(angle) * 6.2f, Mathf.Sin(angle) * 6.2f, 0f);
                tick.transform.localRotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg);
                tick.transform.localScale = i % 3 == 0 ? new Vector3(0.12f, 0.72f, 0.12f) : new Vector3(0.08f, 0.38f, 0.08f);
                AssignMaterial(tick, tickMaterial);
            }

            var needleRoot = new GameObject("BH_EpicClockNeedle");
            needleRoot.transform.SetParent(root.transform, false);
            var needle = needleRoot.AddComponent<LineRenderer>();
            needle.useWorldSpace = false;
            needle.positionCount = 2;
            needle.widthMultiplier = 0.085f;
            needle.sharedMaterial = CreateMaterial("Epic Clock Needle", new Color(1f, 0.86f, 0.28f), 0f, 0.2f, new Color(1f, 0.75f, 0.22f) * 1.8f);
            needle.SetPosition(0, Vector3.zero);
            needle.SetPosition(1, new Vector3(0f, 5.8f, 0f));
            epicClockNeedle = needleRoot.transform;

            var labelRoot = new GameObject("BH_EpicClockLabel");
            labelRoot.transform.SetParent(root.transform, false);
            labelRoot.transform.localPosition = Vector3.zero;
            var label = labelRoot.AddComponent<TextMesh>();
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 32;
            label.characterSize = 0.07f;
            label.color = new Color(0.78f, 0.96f, 1f);
            label.text = "EPIC ORBIT 01\nprogress 0%\ndilation x1.0";
            CreateCanonLabel(root.transform, "Epic Clock", "BLACK HORIZON CLOCK\norbit equals epic", new Vector3(0f, -7.8f, 0f), new Color(0.92f, 0.98f, 1f), 0.055f);
            return label;
        }

        private void CreateArtifactTensionLine(string lineName, Vector3 from, Vector3 to, Color color)
        {
            var lineObject = new GameObject("BH_ArtifactTension_" + SanitizeName(lineName));
            lineObject.transform.SetParent(stagingRoot, false);
            var line = lineObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.positionCount = 2;
            line.widthMultiplier = 0.08f;
            line.sharedMaterial = CreateMaterial(lineName, color, 0f, 0.18f, color * 1.4f);
            line.SetPosition(0, from);
            line.SetPosition(1, to);
        }

        private TextMesh CreateCanonLabel(Transform parent, string labelName, string text, Vector3 localPosition, Color color, float characterSize)
        {
            var labelRoot = new GameObject(CanonClarityLabelPrefix + SanitizeName(labelName));
            labelRoot.transform.SetParent(parent, false);
            labelRoot.transform.localPosition = localPosition;

            var label = labelRoot.AddComponent<TextMesh>();
            label.text = text;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 36;
            label.characterSize = characterSize;
            label.color = color;
            return label;
        }

        private static GameObject CreateOctahedron(string objectName, float size, Material material)
        {
            var mesh = new Mesh
            {
                name = objectName + " Mesh"
            };

            var half = size * 0.5f;
            mesh.vertices = new[]
            {
                new Vector3(0f, half, 0f),
                new Vector3(half, 0f, 0f),
                new Vector3(0f, 0f, half),
                new Vector3(-half, 0f, 0f),
                new Vector3(0f, 0f, -half),
                new Vector3(0f, -half, 0f)
            };
            mesh.triangles = new[]
            {
                0, 1, 2,
                0, 2, 3,
                0, 3, 4,
                0, 4, 1,
                5, 2, 1,
                5, 3, 2,
                5, 4, 3,
                5, 1, 4
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var target = new GameObject(objectName);
            target.AddComponent<MeshFilter>().sharedMesh = mesh;
            target.AddComponent<MeshRenderer>().sharedMaterial = material;
            return target;
        }

        private void ClearFleet()
        {
            if (fleetRoot == null)
            {
                fleetRoot = transform.Find(FleetRootName);
            }

            if (fleetRoot != null)
            {
                DestroyObject(fleetRoot.gameObject);
                fleetRoot = null;
            }

            spawnedShips.Clear();
        }

        private void DestroyChild(string childName)
        {
            var child = transform.Find(childName);
            if (child != null)
            {
                DestroyObject(child.gameObject);
            }
        }

        private static void DestroyObject(GameObject target)
        {
            if (target == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }

        private static void AssignMaterial(GameObject target, Material material)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static Material CreateMaterial(string materialName, Color baseColor, float metallic, float smoothness, Color emission)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = "BH Runtime " + materialName
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", baseColor);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", baseColor);
            }

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
            }

            return material;
        }

        private static string SanitizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "node";
            }

            foreach (var invalid in System.IO.Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalid, '_');
            }

            return value.Replace(' ', '_');
        }
    }
}
