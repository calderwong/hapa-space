using System;
using System.Collections.Generic;
using System.IO;
using HapaBlackHorizon.Interaction;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class Phase13BrowserPilotPresenterPlanDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public string phase;
        public string taskId;
        public string truthStatus;
        public Phase13BrowserPilotPresenterSummary summary = new Phase13BrowserPilotPresenterSummary();
        public Phase13BrowserPilotPresenterBaseline presenterBaseline = new Phase13BrowserPilotPresenterBaseline();
        public Phase13BrowserPilotRecord[] browserPilots = Array.Empty<Phase13BrowserPilotRecord>();
        public Phase13BrowserPilotSafety safety = new Phase13BrowserPilotSafety();

        public Phase13BrowserPilotRecord FindPilot(string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId) || browserPilots == null)
            {
                return null;
            }

            for (var i = 0; i < browserPilots.Length; i++)
            {
                var pilot = browserPilots[i];
                if (pilot != null && string.Equals(pilot.nodeId, nodeId, StringComparison.OrdinalIgnoreCase))
                {
                    return pilot;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class Phase13BrowserPilotPresenterSummary
    {
        public int browserPilotCount;
        public int seedPresenterRowCount;
        public int requiredPresenterRowCount;
        public int requiredRoomMarkerCount;
        public int currentUnityRuntimeSeedCount;
        public int currentUnityPendingCount;
        public int sourceBehaviorEquivalenceVerifiedCount;
        public int physicalPhoneAcceptedCount;
        public int fullParityClaims;
        public bool prefabWrites;
        public bool persistentSceneWrites;
    }

    [Serializable]
    public sealed class Phase13BrowserPilotPresenterBaseline
    {
        public string currentTitle;
        public string[] currentRows = Array.Empty<string>();
        public string currentLimitObservation;
        public string[] requiredProbeNodes = Array.Empty<string>();
        public string[] requiredRows = Array.Empty<string>();
    }

    [Serializable]
    public sealed class Phase13BrowserPilotRecord
    {
        public string nodeId;
        public string displayName;
        public string releaseLane;
        public string currentParityTier;
        public string browserRuntimeStatus;
        public string unityRuntimeStatus;
        public string phoneAcceptanceStatus;
        public string currentPresenterStatus;
        public string requiredPresenterStatus;
        public int parityScore;
        public string shipClass;
        public string cardId;
        public string profileId;
        public Phase13BrowserPilotHull hull = new Phase13BrowserPilotHull();
        public int roomCount;
        public Phase13BrowserPilotRoom[] rooms = Array.Empty<Phase13BrowserPilotRoom>();
        public string[] requiredUnityPresenter = Array.Empty<string>();
        public string[] blockingGaps = Array.Empty<string>();
        public string[] noGoClaims = Array.Empty<string>();
    }

    [Serializable]
    public sealed class Phase13BrowserPilotHull
    {
        public string archetype;
        public string family;
        public string silhouette;
        public string material;
        public string lighting;
        public string[] moduleTags = Array.Empty<string>();
        public string assemblyNote;
    }

    [Serializable]
    public sealed class Phase13BrowserPilotRoom
    {
        public string id;
        public string name;
        public string panel;
        public string socket;
        public string duty;
    }

    [Serializable]
    public sealed class Phase13BrowserPilotSafety
    {
        public bool generatedProposalOnly;
        public bool runtimeStateChanged;
        public bool unityRuntimeVerified;
        public bool sourceBehaviorEquivalenceClaimed;
        public bool physicalPhoneAcceptanceClaimed;
        public bool fullParityClaimed;
        public bool prefabWrites;
        public bool persistentSceneWrites;
        public bool generatedAssetPromotion;
        public bool canonPromotion;
    }

    [DisallowMultipleComponent]
    public sealed class Phase13BrowserPilotPresenterPlanLoader : MonoBehaviour
    {
        public const string ArtifactId = "phase13_unity_browser_pilot_presenter_plan";
        public const string GeneratedPresenterPlanPath = "Assets/HapaBlackHorizon/Data/Generated/phase13_unity_browser_pilot_presenter_plan.json";

        [SerializeField] private TextAsset presenterPlanAsset;
        [SerializeField] private string[] presenterPlanSearchPaths =
        {
            GeneratedPresenterPlanPath
        };

        public Phase13BrowserPilotPresenterPlanDocument CurrentPlan { get; private set; }
        public string LoadedPlanPath { get; private set; }
        public bool HasPlan => CurrentPlan?.browserPilots != null && CurrentPlan.browserPilots.Length > 0;

        public Phase13BrowserPilotPresenterPlanDocument LoadPlan(bool required = false)
        {
            string json = null;
            LoadedPlanPath = null;

            if (presenterPlanAsset != null)
            {
                json = presenterPlanAsset.text;
                LoadedPlanPath = presenterPlanAsset.name;
            }
            else
            {
                json = ReadFirstAvailablePlan(out var sourcePath);
                LoadedPlanPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentPlan = null;
                if (required)
                {
                    throw new FileNotFoundException("No Phase 13 browser-pilot presenter plan found. Expected " + GeneratedPresenterPlanPath + ".");
                }

                return null;
            }

            CurrentPlan = JsonUtility.FromJson<Phase13BrowserPilotPresenterPlanDocument>(json);
            Normalize(CurrentPlan);
            return CurrentPlan;
        }

        public Phase13BrowserPilotRecord FindPilot(string nodeId)
        {
            if (CurrentPlan == null)
            {
                LoadPlan();
            }

            return CurrentPlan?.FindPilot(nodeId);
        }

        private string ReadFirstAvailablePlan(out string sourcePath)
        {
            EnsureSearchPaths();

            foreach (var candidate in presenterPlanSearchPaths)
            {
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                var absolutePath = ToAbsoluteProjectPath(candidate);
                if (!File.Exists(absolutePath))
                {
                    continue;
                }

                sourcePath = candidate;
                return File.ReadAllText(absolutePath);
            }

            sourcePath = null;
            return null;
        }

        private void EnsureSearchPaths()
        {
            if (presenterPlanSearchPaths != null && presenterPlanSearchPaths.Length > 0)
            {
                return;
            }

            presenterPlanSearchPaths = new[]
            {
                GeneratedPresenterPlanPath
            };
        }

        private static string ToAbsoluteProjectPath(string assetOrAbsolutePath)
        {
            if (Path.IsPathRooted(assetOrAbsolutePath))
            {
                return assetOrAbsolutePath;
            }

            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            return string.IsNullOrEmpty(projectRoot)
                ? assetOrAbsolutePath
                : Path.Combine(projectRoot, assetOrAbsolutePath);
        }

        private static void Normalize(Phase13BrowserPilotPresenterPlanDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Phase 13 browser-pilot presenter plan JSON could not be parsed.");
            }

            document.summary ??= new Phase13BrowserPilotPresenterSummary();
            document.presenterBaseline ??= new Phase13BrowserPilotPresenterBaseline();
            document.presenterBaseline.currentRows ??= Array.Empty<string>();
            document.presenterBaseline.requiredProbeNodes ??= Array.Empty<string>();
            document.presenterBaseline.requiredRows ??= Array.Empty<string>();
            document.browserPilots ??= Array.Empty<Phase13BrowserPilotRecord>();
            document.safety ??= new Phase13BrowserPilotSafety();

            for (var i = 0; i < document.browserPilots.Length; i++)
            {
                var pilot = document.browserPilots[i] ?? new Phase13BrowserPilotRecord();
                document.browserPilots[i] = pilot;
                pilot.hull ??= new Phase13BrowserPilotHull();
                pilot.hull.moduleTags ??= Array.Empty<string>();
                pilot.rooms ??= Array.Empty<Phase13BrowserPilotRoom>();
                pilot.requiredUnityPresenter ??= Array.Empty<string>();
                pilot.blockingGaps ??= Array.Empty<string>();
                pilot.noGoClaims ??= Array.Empty<string>();

                for (var roomIndex = 0; roomIndex < pilot.rooms.Length; roomIndex++)
                {
                    pilot.rooms[roomIndex] ??= new Phase13BrowserPilotRoom();
                }
            }
        }
    }

    [DisallowMultipleComponent]
    public sealed class Phase13BrowserPilotPresenterRoot : MonoBehaviour
    {
        public const string PresenterRootName = "BH_Phase13_BrowserPilotPresenters";

        [SerializeField] private Phase13BrowserPilotPresenterPlanLoader presenterPlanLoader;
        [SerializeField] private Phase12ShipParityLoader parityLoader;
        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private ShipSelectionController selectionController;
        [SerializeField] private float presenterScale = 1.05f;
        [SerializeField] private float presenterRadius = 92f;
        [SerializeField] private float presenterLaneHeight = 2.5f;

        private readonly List<NodeShipView> presenterShips = new List<NodeShipView>();
        private Transform presenterRoot;

        public IReadOnlyList<NodeShipView> PresenterShips => presenterShips;
        public int PresenterCount => presenterShips.Count;
        public int RoomMarkerCount => CountRoomMarkers();
        public Phase13BrowserPilotPresenterPlanDocument CurrentPlan => presenterPlanLoader?.CurrentPlan;

        public void Configure(
            Phase13BrowserPilotPresenterPlanLoader loader,
            Phase12ShipParityLoader parity,
            HapaInputRouter router,
            ShipSelectionController selector,
            Transform parent,
            Transform orbitCenter)
        {
            presenterPlanLoader = loader != null ? loader : presenterPlanLoader;
            parityLoader = parity != null ? parity : parityLoader;
            inputRouter = router != null ? router : inputRouter;
            selectionController = selector != null ? selector : selectionController;
            BuildPresenters(parent, orbitCenter);
        }

        public void BuildPresenters(Transform parent, Transform orbitCenter)
        {
            ResolveReferences();
            var plan = presenterPlanLoader != null ? presenterPlanLoader.LoadPlan() : null;
            ClearPresenters();

            if (plan?.browserPilots == null || plan.browserPilots.Length == 0)
            {
                return;
            }

            var resolvedParent = parent != null ? parent : transform;
            presenterRoot = new GameObject(PresenterRootName).transform;
            presenterRoot.SetParent(resolvedParent, false);

            for (var i = 0; i < plan.browserPilots.Length; i++)
            {
                var pilot = plan.browserPilots[i];
                if (pilot == null || string.IsNullOrWhiteSpace(pilot.nodeId))
                {
                    continue;
                }

                var shipObject = new GameObject("BH_Phase13_BrowserPilot_" + SanitizeName(pilot.nodeId));
                shipObject.transform.SetParent(presenterRoot, false);
                shipObject.transform.localScale = Vector3.one * Mathf.Max(0.15f, presenterScale);

                var node = BuildFleetNode(pilot, i);
                var shipView = shipObject.AddComponent<NodeShipView>();
                shipView.Initialize(node);

                var telemetry = shipObject.AddComponent<HapaNodeControlTelemetry>();
                telemetry.Configure(shipView, inputRouter);

                var presenter = shipObject.AddComponent<Phase13BrowserPilotPresenter>();
                presenter.Configure(pilot, shipView);

                var orbit = shipObject.AddComponent<OrbitDriver>();
                orbit.Configure(orbitCenter, node.orbit, presenterLaneHeight);

                presenterShips.Add(shipView);
            }

            selectionController?.RegisterShips(presenterShips);
        }

        public void ClearPresenters()
        {
            if (presenterRoot == null)
            {
                presenterRoot = transform.Find(PresenterRootName);
            }

            if (presenterRoot != null)
            {
                DestroyObject(presenterRoot.gameObject);
                presenterRoot = null;
            }

            presenterShips.Clear();
        }

        public Phase13BrowserPilotPresenter FindPresenter(string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId))
            {
                return null;
            }

            for (var i = 0; i < presenterShips.Count; i++)
            {
                var ship = presenterShips[i];
                if (ship == null || !string.Equals(ship.Node?.id, nodeId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                return ship.GetComponent<Phase13BrowserPilotPresenter>();
            }

            return null;
        }

        public bool ContainsSafeTarget(string nodeId)
        {
            return FindPresenter(nodeId) != null;
        }

        private void ResolveReferences()
        {
            presenterPlanLoader ??= GetComponent<Phase13BrowserPilotPresenterPlanLoader>();
            parityLoader ??= GetComponent<Phase12ShipParityLoader>();
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
            selectionController ??= FindAnyObjectByType<ShipSelectionController>();
        }

        private int CountRoomMarkers()
        {
            var count = 0;
            for (var i = 0; i < presenterShips.Count; i++)
            {
                var ship = presenterShips[i];
                if (ship == null)
                {
                    continue;
                }

                count += ship.GetComponentsInChildren<Phase13BrowserPilotRoomMarker>(true).Length;
            }

            return count;
        }

        private FleetNode BuildFleetNode(Phase13BrowserPilotRecord pilot, int index)
        {
            var rooms = BuildRoomNames(pilot);
            var duties = BuildDuties(pilot);
            var rarity = ResolveRarity(pilot);
            var palette = ResolvePalette(pilot);
            var baseSize = string.Equals(pilot.shipClass, "Utility Scout", StringComparison.OrdinalIgnoreCase) ? 4 : 7;

            return new FleetNode
            {
                id = pilot.nodeId,
                displayName = string.IsNullOrWhiteSpace(pilot.displayName) ? pilot.nodeId : pilot.displayName,
                nodeType = "browser-pilot",
                shipClass = string.IsNullOrWhiteSpace(pilot.shipClass) ? "Browser Pilot Ship" : pilot.shipClass,
                rarity = rarity,
                status = string.IsNullOrWhiteSpace(pilot.unityRuntimeStatus) ? "acceptance_pending" : pilot.unityRuntimeStatus,
                repoHealth = new FleetRepoHealth
                {
                    state = "acceptance_pending",
                    severity = 1,
                    dirtyCount = 0,
                    statusSample = new[]
                    {
                        "browser pilot presenter",
                        "Unity runtime parity pending"
                    }
                },
                stats = new FleetStats
                {
                    size = baseSize,
                    mass = Mathf.Clamp(40 + pilot.parityScore / 2, 35, 90),
                    energy = Mathf.Clamp(45 + pilot.parityScore, 45, 100),
                    armor = string.Equals(rarity, "Legendary", StringComparison.OrdinalIgnoreCase) ? 72 : 58,
                    sensors = 82,
                    cargo = 54,
                    thrust = 64,
                    crewCapacity = Mathf.Clamp(rooms.Length + 2, 4, 9),
                    complexity = Mathf.Clamp(rooms.Length + 4, 4, 10),
                    alignment = 7
                },
                rooms = rooms,
                duties = duties,
                orbit = new FleetOrbit
                {
                    lane = 5 + index,
                    radius = presenterRadius + index * 5f,
                    periodSeconds = 260f + index * 24f,
                    phase = 0.08f + index * 0.21f
                },
                visual = new FleetVisual
                {
                    palette = palette,
                    prefabHint = pilot.shipClass
                },
                provenance = new FleetProvenance
                {
                    nodeMapRole = "Phase 13 browser-pilot presenter; runtime acceptance target only.",
                    metricsSnapshotId = pilot.profileId
                }
            };
        }

        private static string[] BuildRoomNames(Phase13BrowserPilotRecord pilot)
        {
            if (pilot?.rooms == null || pilot.rooms.Length == 0)
            {
                return new[] { "Bridge", "Operations", "Review Gate", "Comms" };
            }

            var values = new string[pilot.rooms.Length];
            for (var i = 0; i < pilot.rooms.Length; i++)
            {
                values[i] = string.IsNullOrWhiteSpace(pilot.rooms[i]?.name) ? "Room " + (i + 1) : pilot.rooms[i].name;
            }

            return values;
        }

        private static string[] BuildDuties(Phase13BrowserPilotRecord pilot)
        {
            if (pilot?.rooms == null || pilot.rooms.Length == 0)
            {
                return new[] { "pilot acceptance", "room marker proof", "safe command target" };
            }

            var values = new string[pilot.rooms.Length];
            for (var i = 0; i < pilot.rooms.Length; i++)
            {
                values[i] = string.IsNullOrWhiteSpace(pilot.rooms[i]?.duty) ? "pilot acceptance duty" : pilot.rooms[i].duty;
            }

            return values;
        }

        private static string ResolveRarity(Phase13BrowserPilotRecord pilot)
        {
            var material = pilot?.hull?.material ?? string.Empty;
            if (material.IndexOf("legendary", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Legendary";
            }

            if (material.IndexOf("epic", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Epic";
            }

            return "Rare";
        }

        private static string ResolvePalette(Phase13BrowserPilotRecord pilot)
        {
            var material = pilot?.hull?.material ?? string.Empty;
            var shipClass = pilot?.shipClass ?? string.Empty;

            if (material.IndexOf("amber", StringComparison.OrdinalIgnoreCase) >= 0 ||
                shipClass.IndexOf("relay", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "gold";
            }

            if (shipClass.IndexOf("scout", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "cyan";
            }

            return "violet";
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

        private static string SanitizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "pilot";
            }

            foreach (var invalid in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalid, '_');
            }

            return value.Replace(' ', '_');
        }
    }

    [DisallowMultipleComponent]
    public sealed class Phase13BrowserPilotPresenter : MonoBehaviour
    {
        private const string PresenterOverlayRootName = "BH_Phase13_PresenterOverlay";
        private const string RoomMarkerRootName = "BH_Phase13_RoomMarkers";

        [SerializeField] private string nodeId;
        [SerializeField] private string displayName;
        [SerializeField] private string currentParityTier;
        [SerializeField] private string unityRuntimeStatus;
        [SerializeField] private string cardId;
        [SerializeField] private string profileId;
        [SerializeField] private string hullFamily;
        [SerializeField] private NodeShipView shipView;

        public string NodeId => nodeId;
        public string DisplayName => displayName;
        public string CurrentParityTier => currentParityTier;
        public string UnityRuntimeStatus => unityRuntimeStatus;
        public string CardId => cardId;
        public string ProfileId => profileId;
        public string HullFamily => hullFamily;
        public NodeShipView ShipView => shipView;
        public int RoomMarkerCount => GetComponentsInChildren<Phase13BrowserPilotRoomMarker>(true).Length;

        public void Configure(Phase13BrowserPilotRecord pilot, NodeShipView view)
        {
            shipView = view != null ? view : GetComponent<NodeShipView>();
            nodeId = pilot?.nodeId ?? shipView?.Node?.id ?? string.Empty;
            displayName = pilot?.displayName ?? nodeId;
            currentParityTier = pilot?.currentParityTier ?? "browser_walkable_pilot";
            unityRuntimeStatus = pilot?.unityRuntimeStatus ?? "acceptance_pending";
            cardId = pilot?.cardId ?? string.Empty;
            profileId = pilot?.profileId ?? string.Empty;
            hullFamily = pilot?.hull?.family ?? pilot?.shipClass ?? "Browser Pilot Ship";

            ClearGeneratedChildren();
            BuildExteriorBadge(pilot);
            BuildInteriorRoomMarkers(pilot);
        }

        private void BuildExteriorBadge(Phase13BrowserPilotRecord pilot)
        {
            var root = new GameObject(PresenterOverlayRootName).transform;
            root.SetParent(transform, false);
            root.localPosition = new Vector3(0f, 5.3f, 0f);

            var text = root.gameObject.AddComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 36;
            text.characterSize = 0.022f;
            text.color = ResolveAccentColor(pilot);
            text.text =
                Safe(displayName) + "\n" +
                Safe(hullFamily) + " / " + Safe(currentParityTier) + "\n" +
                "Unity " + Safe(unityRuntimeStatus) + " / card " + Safe(cardId);

            var badge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            badge.name = "BH_Phase13_AcceptancePendingBadge";
            badge.transform.SetParent(root, false);
            badge.transform.localPosition = new Vector3(0f, -0.32f, 0.04f);
            badge.transform.localScale = new Vector3(5.8f, 0.14f, 0.18f);
            AssignMaterial(badge, CreateMaterial("Phase13 Acceptance Badge", new Color(0.04f, 0.08f, 0.1f, 0.88f), ResolveAccentColor(pilot) * 0.9f));
        }

        private void BuildInteriorRoomMarkers(Phase13BrowserPilotRecord pilot)
        {
            var interiorRoot = shipView != null ? shipView.InteriorRoot : null;
            if (interiorRoot == null)
            {
                return;
            }

            var markerRoot = new GameObject(RoomMarkerRootName).transform;
            markerRoot.SetParent(interiorRoot, false);
            markerRoot.localPosition = Vector3.zero;

            var rooms = pilot?.rooms ?? Array.Empty<Phase13BrowserPilotRoom>();
            for (var i = 0; i < rooms.Length; i++)
            {
                var room = rooms[i] ?? new Phase13BrowserPilotRoom();
                var markerObject = new GameObject("BH_Phase13_RoomMarker_" + i.ToString("00") + "_" + SanitizeName(room.name));
                markerObject.transform.SetParent(markerRoot, false);
                markerObject.transform.localPosition = new Vector3(3.05f, 1.25f, i * 8.5f - 1.9f);
                markerObject.transform.localRotation = Quaternion.Euler(0f, -18f, 0f);

                var marker = markerObject.AddComponent<Phase13BrowserPilotRoomMarker>();
                marker.Configure(nodeId, room.name, room.panel, room.socket, room.duty, cardId, profileId);

                var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = "BH_Phase13_RoomMarkerPost";
                post.transform.SetParent(markerObject.transform, false);
                post.transform.localPosition = new Vector3(-0.15f, -0.55f, 0f);
                post.transform.localScale = new Vector3(0.08f, 1.1f, 0.08f);
                AssignMaterial(post, CreateMaterial("Phase13 Room Marker Post", new Color(0.02f, 0.08f, 0.09f), ResolveAccentColor(pilot) * 0.7f));

                var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                panel.name = "BH_Phase13_RoomMarkerPanel";
                panel.transform.SetParent(markerObject.transform, false);
                panel.transform.localPosition = new Vector3(0.55f, 0.05f, 0f);
                panel.transform.localScale = new Vector3(1.35f, 0.46f, 0.08f);
                AssignMaterial(panel, CreateMaterial("Phase13 Room Marker Panel", new Color(0.025f, 0.04f, 0.055f), ResolveAccentColor(pilot) * 0.45f));

                var label = new GameObject("BH_Phase13_RoomMarkerLabel");
                label.transform.SetParent(markerObject.transform, false);
                label.transform.localPosition = new Vector3(0.55f, 0.08f, -0.08f);
                label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                var text = label.AddComponent<TextMesh>();
                text.anchor = TextAnchor.MiddleCenter;
                text.alignment = TextAlignment.Center;
                text.fontSize = 22;
                text.characterSize = 0.011f;
                text.color = ResolveAccentColor(pilot);
                text.text = Safe(room.name) + "\n" + Safe(room.panel) + "\n" + Safe(room.socket);
            }
        }

        private void ClearGeneratedChildren()
        {
            DestroyChild(transform, PresenterOverlayRootName);

            if (shipView?.InteriorRoot != null)
            {
                DestroyChild(shipView.InteriorRoot, RoomMarkerRootName);
            }
        }

        private static void DestroyChild(Transform parent, string childName)
        {
            var child = parent == null ? null : parent.Find(childName);
            if (child == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(child.gameObject);
            }
            else
            {
                DestroyImmediate(child.gameObject);
            }
        }

        private static Color ResolveAccentColor(Phase13BrowserPilotRecord pilot)
        {
            var material = pilot?.hull?.material ?? string.Empty;
            if (material.IndexOf("amber", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new Color(1f, 0.78f, 0.24f);
            }

            if (material.IndexOf("steel", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new Color(0.42f, 0.9f, 1f);
            }

            return new Color(0.1f, 0.9f, 1f);
        }

        private static void AssignMaterial(GameObject target, Material material)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static Material CreateMaterial(string materialName, Color baseColor, Color emission)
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

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
            }

            return material;
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "unknown" : value;
        }

        private static string SanitizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "room";
            }

            foreach (var invalid in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalid, '_');
            }

            return value.Replace(' ', '_');
        }
    }

    [DisallowMultipleComponent]
    public sealed class Phase13BrowserPilotRoomMarker : MonoBehaviour
    {
        [SerializeField] private string nodeId;
        [SerializeField] private string roomName;
        [SerializeField] private string panel;
        [SerializeField] private string socket;
        [SerializeField] private string duty;
        [SerializeField] private string cardId;
        [SerializeField] private string profileId;

        public string NodeId => nodeId;
        public string RoomName => roomName;
        public string Panel => panel;
        public string Socket => socket;
        public string Duty => duty;
        public string CardId => cardId;
        public string ProfileId => profileId;

        public void Configure(string node, string room, string panelLabel, string socketId, string dutyName, string card, string profile)
        {
            nodeId = node ?? string.Empty;
            roomName = room ?? string.Empty;
            panel = panelLabel ?? string.Empty;
            socket = socketId ?? string.Empty;
            duty = dutyName ?? string.Empty;
            cardId = card ?? string.Empty;
            profileId = profile ?? string.Empty;
        }
    }
}
