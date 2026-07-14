using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using HapaBlackHorizon.Interaction;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class HapaNodeControlTelemetry : MonoBehaviour
    {
        private const string SurfaceRootName = "_NodeControlTelemetry";
        private const string StandbySummary = "standby";
        private const float ExteriorLabelCharacterSize = 0.022f;
        private const float InteriorTelemetryCharacterSize = 0.018f;
        private const float InteriorPanelSurfaceCharacterSize = 0.012f;
        private const float InteriorWayfindingCharacterSize = 0.014f;

        [Header("Runtime Wiring")]
        [SerializeField] private NodeShipView shipView;
        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private NodeRuntimeStateEntry runtimeState;
        [SerializeField] private RoomPanelPreset roomPanelPreset;
        [SerializeField] private OverwatchEventRecord[] overwatchEvents = Array.Empty<OverwatchEventRecord>();
        [SerializeField] private OverwatchEventFilter overwatchFilter = new OverwatchEventFilter();
        [SerializeField] private CrewDutyNode crewDutyReplay;

        [Header("Visuals")]
        [SerializeField] private float pulseDuration = 1.35f;
        [SerializeField] private Color panelBaseColor = new Color(0.018f, 0.03f, 0.045f, 1f);
        [SerializeField] private Color socketIdleColor = new Color(0.06f, 0.18f, 0.22f, 1f);
        [SerializeField] private Color pulseColor = new Color(0.28f, 1f, 0.68f, 1f);

        private readonly List<TextMesh> telemetryTexts = new List<TextMesh>();
        private readonly List<Renderer> pulseRenderers = new List<Renderer>();
        private readonly List<HapaNodeControlSocket> sockets = new List<HapaNodeControlSocket>();
        private readonly List<HapaRoomPanelSurface> roomPanelSurfaces = new List<HapaRoomPanelSurface>();
        private readonly List<HapaRoomWayfindingMarker> roomWayfindingMarkers = new List<HapaRoomWayfindingMarker>();
        private readonly List<HapaCrewDutyReplayPanel> crewDutyReplayPanels = new List<HapaCrewDutyReplayPanel>();
        private readonly StringBuilder textBuilder = new StringBuilder(1024);

        private Transform surfaceRoot;
        private Transform exteriorSurfaceRoot;
        private Transform exteriorLabelRoot;
        private TextMesh exteriorLabel;
        private string lastCommandSummary = StandbySummary;
        private bool lastCommandUsedReadOnlyDuty;
        private string lastReadOnlyDutyStatus = string.Empty;
        private string lastReadOnlyDutyId = string.Empty;
        private float pulseRemaining;
        private bool subscribedToRouter;
        private bool exteriorLabelSuppressed;
        private bool exteriorSurfaceSuppressed;
        private int roomPanelCount;

        public NodeShipView ShipView => shipView;
        public string NodeId => shipView?.Node?.id ?? string.Empty;
        public int RoomPanelCount => roomPanelCount;
        public int SocketCount => sockets.Count;
        public string LastCommandSummary => lastCommandSummary;
        public int BoundPanelCount => roomPanelPreset?.PanelCount() ?? 0;
        public int BackedPanelCount => roomPanelPreset?.BackedPanelCount() ?? 0;
        public int RoomPanelSurfaceCount => roomPanelSurfaces.Count;
        public int RoomWayfindingMarkerCount => roomWayfindingMarkers.Count;
        public int RoomWayfindingPresetBackedCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < roomWayfindingMarkers.Count; i++)
                {
                    if (roomWayfindingMarkers[i] != null && roomWayfindingMarkers[i].IsPresetBacked)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public int RoomWayfindingGroupContextCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < roomWayfindingMarkers.Count; i++)
                {
                    if (roomWayfindingMarkers[i] != null && roomWayfindingMarkers[i].HasGroupContext)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public bool LastCommandUsedReadOnlyDuty => lastCommandUsedReadOnlyDuty;
        public string LastReadOnlyDutyStatus => lastReadOnlyDutyStatus;
        public string LastReadOnlyDutyId => lastReadOnlyDutyId;
        public int RealLocalRoomPanelCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < roomPanelSurfaces.Count; i++)
                {
                    if (roomPanelSurfaces[i] != null && roomPanelSurfaces[i].IsRealLocalBacking)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public int OpenableRoomPanelCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < roomPanelSurfaces.Count; i++)
                {
                    if (roomPanelSurfaces[i] != null && roomPanelSurfaces[i].CanOpenBacking)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public int RoomPanelProvenanceCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < roomPanelSurfaces.Count; i++)
                {
                    if (roomPanelSurfaces[i] != null && !string.IsNullOrWhiteSpace(roomPanelSurfaces[i].Provenance))
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public int OverwatchEventCount => overwatchEvents?.Length ?? 0;
        public int FilteredOverwatchEventCount => CountFilteredOverwatchEvents();
        public bool HasActiveOverwatchFilter => overwatchFilter != null && overwatchFilter.HasExplicitFilter;
        public string ActiveOverwatchFilterLabel => BuildOverwatchFilterLabel();
        public OverwatchEventRecord PrimaryOverwatchEvent => FindPrimaryOverwatchEvent();
        public int NodeSpecificOverwatchEventCount
        {
            get
            {
                var count = 0;
                if (overwatchEvents == null)
                {
                    return count;
                }

                for (var i = 0; i < overwatchEvents.Length; i++)
                {
                    if (overwatchEvents[i] != null &&
                        string.Equals(overwatchEvents[i].mappedNodeId, NodeId, StringComparison.OrdinalIgnoreCase))
                    {
                        count++;
                    }
                }

                return count;
            }
        }
        public int CrewSlotCount => crewDutyReplay?.crew?.Length ?? 0;
        public int CrewDutyAssignmentCount => crewDutyReplay?.duties?.Length ?? 0;
        public int CrewReplayEventCount => crewDutyReplay?.replayEvents?.Length ?? 0;
        public bool CrewDutySafeReplayOnly => crewDutyReplay != null && crewDutyReplay.IsSafeReplayOnly;
        public CrewDutyAssignment PrimaryCrewDuty => crewDutyReplay?.PrimaryDuty();
        public CrewReplayEvent PrimaryCrewReplayEvent => crewDutyReplay?.PrimaryReplayEvent();
        public int CrewDutyReplayInteriorPanelCount => crewDutyReplayPanels.Count;
        public int CrewDutyReplayTimelineItemCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < crewDutyReplayPanels.Count; i++)
                {
                    if (crewDutyReplayPanels[i] != null)
                    {
                        count += crewDutyReplayPanels[i].TimelineItemCount;
                    }
                }

                return count;
            }
        }
        public int CrewDutyReplayEvidenceLinkedItemCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < crewDutyReplayPanels.Count; i++)
                {
                    if (crewDutyReplayPanels[i] != null)
                    {
                        count += crewDutyReplayPanels[i].EvidenceLinkedItemCount;
                    }
                }

                return count;
            }
        }
        public int CrewDutyReplayTruthStatusItemCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < crewDutyReplayPanels.Count; i++)
                {
                    if (crewDutyReplayPanels[i] != null)
                    {
                        count += crewDutyReplayPanels[i].TruthStatusItemCount;
                    }
                }

                return count;
            }
        }
        public bool CrewDutyReplayPanelsVisualOnly
        {
            get
            {
                if (crewDutyReplayPanels.Count == 0)
                {
                    return false;
                }

                for (var i = 0; i < crewDutyReplayPanels.Count; i++)
                {
                    if (crewDutyReplayPanels[i] == null || !crewDutyReplayPanels[i].IsVisualOnly)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public bool HasRoomPanelGroup(string group)
        {
            if (string.IsNullOrWhiteSpace(group))
            {
                return false;
            }

            for (var i = 0; i < roomPanelSurfaces.Count; i++)
            {
                if (roomPanelSurfaces[i] != null &&
                    string.Equals(roomPanelSurfaces[i].Group, group, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void OnEnable()
        {
            ResolveReferences();
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Update()
        {
            if (pulseRemaining <= 0f)
            {
                return;
            }

            pulseRemaining = Mathf.Max(0f, pulseRemaining - Time.unscaledDeltaTime);
            var amount = Mathf.Clamp01(pulseRemaining / Mathf.Max(0.01f, pulseDuration));
            ApplyPulse(amount);
        }

        private void LateUpdate()
        {
            if (exteriorLabelRoot == null || !exteriorLabelRoot.gameObject.activeInHierarchy)
            {
                return;
            }

            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            exteriorLabelRoot.rotation = Quaternion.LookRotation(
                exteriorLabelRoot.position - mainCamera.transform.position,
                mainCamera.transform.up);
        }

        public void Configure(
            NodeShipView view,
            HapaInputRouter router,
            NodeRuntimeStateEntry nodeRuntimeState = null,
            RoomPanelPreset panelPreset = null,
            OverwatchEventRecord[] nodeOverwatchEvents = null,
            CrewDutyNode nodeCrewDutyReplay = null)
        {
            Unsubscribe();
            shipView = view != null ? view : shipView;
            inputRouter = router != null ? router : inputRouter;
            runtimeState = nodeRuntimeState ?? shipView?.RuntimeState;
            roomPanelPreset = panelPreset;
            overwatchEvents = nodeOverwatchEvents ?? Array.Empty<OverwatchEventRecord>();
            crewDutyReplay = nodeCrewDutyReplay;
            ResolveReferences();
            BuildSurfaces();
            Subscribe();
        }

        public void SetRuntimeState(NodeRuntimeStateEntry nodeRuntimeState)
        {
            runtimeState = nodeRuntimeState;
            RefreshTelemetryText();
        }

        public void SetExteriorLabelSuppressed(bool suppressed)
        {
            exteriorLabelSuppressed = suppressed;
            ApplyExteriorLabelVisibility();
        }

        public void SetExteriorSurfaceSuppressed(bool suppressed)
        {
            exteriorSurfaceSuppressed = suppressed;
            ApplyExteriorSurfaceVisibility();
            ApplyExteriorLabelVisibility();
        }

        public void SetRoomPanelPreset(RoomPanelPreset panelPreset)
        {
            roomPanelPreset = panelPreset;
            RefreshTelemetryText();
        }

        public void SetOverwatchEvents(OverwatchEventRecord[] eventsForNode)
        {
            overwatchEvents = eventsForNode ?? Array.Empty<OverwatchEventRecord>();
            RefreshTelemetryText();
        }

        public void SetCrewDutyReplay(CrewDutyNode nodeCrewDutyReplay)
        {
            crewDutyReplay = nodeCrewDutyReplay;
            RefreshTelemetryText();
        }

        public void SetOverwatchFilter(string actor, string eventType, string taskId, string reviewState)
        {
            overwatchFilter ??= new OverwatchEventFilter();
            overwatchFilter.actor = actor ?? string.Empty;
            overwatchFilter.eventType = eventType ?? string.Empty;
            overwatchFilter.taskId = taskId ?? string.Empty;
            overwatchFilter.reviewState = reviewState ?? string.Empty;
            overwatchFilter.nodeId = NodeId;
            overwatchFilter.maxCount = Mathf.Max(1, overwatchFilter.maxCount);
            overwatchFilter.includeProjectFallback = true;
            RefreshTelemetryText();
        }

        public bool ApplyOverwatchFilter(string filterKind, string filterValue)
        {
            var normalizedKind = Normalize(filterKind);
            if (string.IsNullOrWhiteSpace(normalizedKind))
            {
                return false;
            }

            overwatchFilter ??= new OverwatchEventFilter();
            switch (normalizedKind)
            {
                case "actor":
                    overwatchFilter.actor = filterValue ?? string.Empty;
                    break;
                case "type":
                case "eventtype":
                    overwatchFilter.eventType = filterValue ?? string.Empty;
                    break;
                case "task":
                case "taskid":
                    overwatchFilter.taskId = filterValue ?? string.Empty;
                    break;
                case "state":
                case "reviewstate":
                    overwatchFilter.reviewState = filterValue ?? string.Empty;
                    break;
                default:
                    return false;
            }

            overwatchFilter.nodeId = NodeId;
            overwatchFilter.maxCount = Mathf.Max(1, overwatchFilter.maxCount);
            overwatchFilter.includeProjectFallback = true;
            RefreshTelemetryText();
            return true;
        }

        public bool CycleOverwatchFilter(string filterKind, int direction)
        {
            var normalizedKind = Normalize(filterKind);
            if (string.IsNullOrWhiteSpace(normalizedKind))
            {
                return false;
            }

            var values = CollectFilterValues(normalizedKind);
            if (values.Count == 0)
            {
                return false;
            }

            var current = CurrentFilterValue(normalizedKind);
            var currentIndex = string.IsNullOrWhiteSpace(current) ? -1 : values.FindIndex(value => Matches(value, current));
            var nextIndex = Mod(currentIndex + (direction == 0 ? 1 : direction), values.Count);
            return ApplyOverwatchFilter(filterKind, values[nextIndex]);
        }

        public void ClearOverwatchFilter()
        {
            SetOverwatchFilter(null, null, null, null);
        }

        private void HandleCommand(HapaCommand command)
        {
            if (!TargetsThisNode(command))
            {
                return;
            }

            lastCommandSummary = FormatCommandSummary(command);
            pulseRemaining = pulseDuration;
            RefreshTelemetryText();

            var socketMatched = false;
            for (var i = 0; i < sockets.Count; i++)
            {
                var socket = sockets[i];
                if (socket == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(command.socketId) || socket.MatchesSocket(command.socketId))
                {
                    socket.Pulse(pulseColor);
                    socketMatched = true;
                }
            }

            if (!socketMatched && sockets.Count > 0)
            {
                sockets[0].Pulse(pulseColor);
            }

            Debug.Log(
                lastCommandUsedReadOnlyDuty
                    ? $"Hapa node control telemetry displayed read-only duty '{lastReadOnlyDutyId}' for '{NodeId}'. Card '{command.cardId}', socket '{command.socketId}'. No repo or service mutation performed."
                    : $"Hapa node control telemetry received {command.type} for '{NodeId}'. Card '{command.cardId}', socket '{command.socketId}'. Visual-only; no repo or service mutation performed.",
                this);
        }

        private bool TargetsThisNode(HapaCommand command)
        {
            var node = shipView?.Node;
            if (node == null)
            {
                return false;
            }

            if (command.type == HapaCommandType.SelectShip ||
                command.type == HapaCommandType.CycleOverwatchFilter ||
                command.type == HapaCommandType.ApplyOverwatchFilter ||
                command.type == HapaCommandType.ClearOverwatchFilter)
            {
                return Matches(command.targetId, node.id) ||
                       Matches(command.targetId, node.displayName) ||
                       Matches(command.targetId, shipView.name);
            }

            if (command.type != HapaCommandType.PlayNodeDutyCard && command.type != HapaCommandType.PlaySafeDutyCard)
            {
                return false;
            }

            return Matches(command.targetId, node.id) ||
                   Matches(command.targetId, node.displayName) ||
                   Matches(command.targetId, shipView.name);
        }

        private void BuildSurfaces()
        {
            ClearSurfaces();

            if (shipView == null || shipView.Node == null)
            {
                return;
            }

            var accent = ResolveStatusColor(shipView.Node);
            pulseColor = accent;
            surfaceRoot = new GameObject(SurfaceRootName).transform;
            surfaceRoot.SetParent(transform, false);
            surfaceRoot.localPosition = Vector3.zero;
            surfaceRoot.localRotation = Quaternion.identity;

            BuildExteriorBeacon(accent);
            BuildInteriorPanels(accent);
            RefreshTelemetryText();
        }

        private void BuildExteriorBeacon(Color accent)
        {
            exteriorSurfaceRoot = new GameObject("BH_NodeTelemetryExterior").transform;
            exteriorSurfaceRoot.SetParent(surfaceRoot, false);
            exteriorSurfaceRoot.localPosition = Vector3.zero;

            var beacon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            beacon.name = "BH_NodeTelemetryBeacon";
            beacon.transform.SetParent(exteriorSurfaceRoot, false);
            beacon.transform.localPosition = new Vector3(0f, 4.3f, 0f);
            beacon.transform.localScale = new Vector3(0.42f, 0.42f, 0.42f);
            AssignMaterial(beacon, CreateMaterial("Node Telemetry Beacon", accent * 0.85f, accent));

            var beaconRenderer = beacon.GetComponent<Renderer>();
            if (beaconRenderer != null)
            {
                pulseRenderers.Add(beaconRenderer);
            }

            var ringObject = new GameObject("BH_NodeTelemetryRing");
            ringObject.transform.SetParent(exteriorSurfaceRoot, false);
            ringObject.transform.localPosition = new Vector3(0f, 4.3f, 0f);

            var ring = ringObject.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = 48;
            ring.widthMultiplier = 0.035f;
            ring.sharedMaterial = CreateMaterial("Node Telemetry Ring", accent * 0.65f, accent * 0.4f);
            for (var i = 0; i < ring.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / ring.positionCount;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * 1.1f, 0f, Mathf.Sin(angle) * 1.1f));
            }

            exteriorLabelRoot = new GameObject("BH_NodeTelemetryLabel").transform;
            exteriorLabelRoot.SetParent(exteriorSurfaceRoot, false);
            exteriorLabelRoot.localPosition = new Vector3(0f, 5f, 0f);

            exteriorLabel = exteriorLabelRoot.gameObject.AddComponent<TextMesh>();
            exteriorLabel.anchor = TextAnchor.MiddleCenter;
            exteriorLabel.alignment = TextAlignment.Center;
            exteriorLabel.fontSize = 34;
            exteriorLabel.characterSize = ExteriorLabelCharacterSize;
            exteriorLabel.color = accent;
            ApplyExteriorSurfaceVisibility();
            ApplyExteriorLabelVisibility();
        }

        private void BuildInteriorPanels(Color accent)
        {
            if (shipView.InteriorRoot == null)
            {
                return;
            }

            var rooms = shipView.InteriorRoot.GetComponentsInChildren<HapaShipInteriorRoom>(true);
            if (rooms.Length == 0)
            {
                CreateRoomPanel(shipView.InteriorRoot, null, 0, accent);
                return;
            }

            for (var i = 0; i < rooms.Length; i++)
            {
                if (rooms[i] != null)
                {
                    CreateRoomPanel(rooms[i].transform, rooms[i], i, accent);
                }
            }
        }

        private void CreateRoomPanel(Transform parent, HapaShipInteriorRoom room, int index, Color accent)
        {
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "BH_NodeControlTelemetryPanel";
            panel.transform.SetParent(parent, false);
            panel.transform.localPosition = new Vector3(0f, 1.35f, -2.92f);
            panel.transform.localScale = new Vector3(4.55f, 1.72f, 0.08f);
            AssignMaterial(panel, CreateMaterial("Node Control Panel", panelBaseColor, accent * 0.22f));

            var panelRenderer = panel.GetComponent<Renderer>();
            if (panelRenderer != null)
            {
                pulseRenderers.Add(panelRenderer);
            }

            var textObject = new GameObject("BH_NodeControlTelemetryText");
            textObject.transform.SetParent(parent, false);
            textObject.transform.localPosition = new Vector3(0f, 1.48f, -3.02f);
            textObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

            var text = textObject.AddComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 26;
            text.characterSize = InteriorTelemetryCharacterSize;
            text.color = accent;
            telemetryTexts.Add(text);

            var socket = GameObject.CreatePrimitive(PrimitiveType.Cube);
            socket.name = "BH_NodeControlSocket_" + index.ToString("00");
            socket.transform.SetParent(parent, false);
            socket.transform.localPosition = new Vector3(-1.75f, 0.32f, -2.82f);
            socket.transform.localScale = new Vector3(0.72f, 0.28f, 0.18f);
            AssignMaterial(socket, CreateMaterial("Node Control Socket", socketIdleColor, accent * 0.18f));

            var controlSocket = socket.AddComponent<HapaNodeControlSocket>();
            controlSocket.Configure(NodeId, ResolveSocketId(room, index), ResolveDuty(room, index), room?.RoomName ?? "Node Control");
            sockets.Add(controlSocket);

            CreateManifestPanelSurfaces(parent, room, index, accent);
            CreateRoomWayfindingMarker(parent, room, index, accent);
            CreateCrewDutyReplayPanel(parent, room, index, accent);
            roomPanelCount++;
        }

        private void CreateCrewDutyReplayPanel(Transform parent, HapaShipInteriorRoom room, int roomIndex, Color accent)
        {
            if (crewDutyReplay == null || roomIndex != 0)
            {
                return;
            }

            var timelineItems = crewDutyReplay.replayEvents ?? Array.Empty<CrewReplayEvent>();
            var visibleItemCount = Mathf.Min(3, timelineItems.Length);
            var evidenceLinkedItemCount = CountEvidenceLinkedReplayItems(timelineItems, visibleItemCount);
            var truthStatusItemCount = CountTruthStatusReplayItems(timelineItems, visibleItemCount);

            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "BH_CrewDutyReplayTimelinePanel";
            panel.transform.SetParent(parent, false);
            panel.transform.localPosition = new Vector3(2.42f, 1.44f, -2.66f);
            panel.transform.localScale = new Vector3(1.78f, 1.42f, 0.08f);
            AssignMaterial(panel, CreateMaterial("Crew Duty Replay Panel", new Color(0.025f, 0.035f, 0.058f, 1f), accent * 0.3f));

            var renderer = panel.GetComponent<Renderer>();
            if (renderer != null)
            {
                pulseRenderers.Add(renderer);
            }

            var marker = panel.AddComponent<HapaCrewDutyReplayPanel>();
            var displayText = BuildCrewDutyReplayPanelText(crewDutyReplay, visibleItemCount);
            marker.Configure(
                NodeId,
                room?.RoomName ?? "Crew Replay",
                "crew_duty_replay.json",
                displayText,
                visibleItemCount,
                evidenceLinkedItemCount,
                truthStatusItemCount);
            crewDutyReplayPanels.Add(marker);

            var textObject = new GameObject("BH_CrewDutyReplayTimelineText");
            textObject.transform.SetParent(parent, false);
            textObject.transform.localPosition = new Vector3(2.42f, 1.48f, -2.76f);
            textObject.transform.localRotation = Quaternion.identity;

            var text = textObject.AddComponent<TextMesh>();
            text.text = displayText;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 18;
            text.characterSize = 0.0105f;
            text.color = accent;
        }

        private static int CountEvidenceLinkedReplayItems(CrewReplayEvent[] timelineItems, int visibleItemCount)
        {
            var count = 0;
            for (var i = 0; i < visibleItemCount; i++)
            {
                var item = timelineItems[i];
                if (item != null &&
                    (!string.IsNullOrWhiteSpace(item.taskId) ||
                     !string.IsNullOrWhiteSpace(item.sourceEventId) ||
                     !string.IsNullOrWhiteSpace(item.id)))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountTruthStatusReplayItems(CrewReplayEvent[] timelineItems, int visibleItemCount)
        {
            var count = 0;
            for (var i = 0; i < visibleItemCount; i++)
            {
                if (timelineItems[i] != null && !string.IsNullOrWhiteSpace(timelineItems[i].truthStatus))
                {
                    count++;
                }
            }

            return count;
        }

        private static string BuildCrewDutyReplayPanelText(CrewDutyNode nodeReplay, int visibleItemCount)
        {
            var builder = new StringBuilder(512);
            builder.Append("CREW DUTY REPLAY").Append('\n')
                .Append("crew ").Append(nodeReplay?.crew?.Length ?? 0)
                .Append(" / duties ").Append(nodeReplay?.duties?.Length ?? 0)
                .Append(" / visual").Append('\n');

            var duty = nodeReplay?.PrimaryDuty();
            if (duty != null)
            {
                builder.Append(Compact(duty.label, 22))
                    .Append(" / ")
                    .Append(Safe(duty.truthStatus))
                    .Append('\n');
            }

            var events = nodeReplay?.replayEvents ?? Array.Empty<CrewReplayEvent>();
            if (visibleItemCount == 0)
            {
                builder.Append("timeline: awaiting board evidence").Append('\n');
            }

            for (var i = 0; i < visibleItemCount; i++)
            {
                var replay = events[i];
                if (replay == null)
                {
                    continue;
                }

                builder.Append(ShortTimestamp(replay.observedAt))
                    .Append(" ")
                    .Append(Compact(replay.actor, 10))
                    .Append(" / ")
                    .Append(Safe(replay.truthStatus))
                    .Append('\n')
                    .Append(Compact(!string.IsNullOrWhiteSpace(replay.taskId) ? replay.taskId : replay.sourceEventId, 28))
                    .Append('\n');
            }

            builder.Append("evidence board/runtime");
            return builder.ToString();
        }

        private void CreateRoomWayfindingMarker(Transform parent, HapaShipInteriorRoom room, int roomIndex, Color accent)
        {
            var definitions = ResolvePanelDefinitions(room, roomIndex);
            var groupSummary = BuildGroupSummary(definitions);
            var presetPanelCount = definitions?.Length ?? 0;
            var safePanelCount = CountSafePanels(definitions);
            var roomName = room?.RoomName ?? "Node Control";
            var duty = ResolveDuty(room, roomIndex);

            var markerRoot = new GameObject("BH_RoomWayfindingMarker_" + roomIndex.ToString("00"));
            markerRoot.transform.SetParent(parent, false);
            markerRoot.transform.localPosition = new Vector3(-2.58f, 1.55f, -2.58f);
            markerRoot.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

            var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = "BH_RoomWayfindingRail";
            rail.transform.SetParent(markerRoot.transform, false);
            rail.transform.localPosition = new Vector3(0f, -0.42f, 0.03f);
            rail.transform.localScale = new Vector3(0.09f, 1.28f, 0.08f);
            AssignMaterial(rail, CreateMaterial("Room Wayfinding Rail", accent * 0.55f, accent * 0.35f));

            var bead = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bead.name = "BH_RoomWayfindingNode";
            bead.transform.SetParent(markerRoot.transform, false);
            bead.transform.localPosition = new Vector3(0f, 0.34f, 0f);
            bead.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
            AssignMaterial(bead, CreateMaterial("Room Wayfinding Node", PanelSurfaceColor(PrimaryPanel(definitions)), accent * 0.4f));

            var textObject = new GameObject("BH_RoomWayfindingText");
            textObject.transform.SetParent(markerRoot.transform, false);
            textObject.transform.localPosition = new Vector3(0.72f, 0f, -0.1f);
            textObject.transform.localRotation = Quaternion.identity;

            var text = textObject.AddComponent<TextMesh>();
            text.text = "ROOM " + (roomIndex + 1).ToString("00") + "\n" +
                        Compact(roomName, 20) + "\n" +
                        "duty " + Compact(duty, 24) + "\n" +
                        "groups " + Compact(groupSummary, 30) + "\n" +
                        "safe " + safePanelCount + "/" + presetPanelCount + " panels";
            text.anchor = TextAnchor.MiddleLeft;
            text.alignment = TextAlignment.Left;
            text.fontSize = 22;
            text.characterSize = InteriorWayfindingCharacterSize;
            text.color = accent;

            var marker = markerRoot.AddComponent<HapaRoomWayfindingMarker>();
            marker.Configure(
                NodeId,
                roomName,
                duty,
                groupSummary,
                presetPanelCount,
                safePanelCount,
                presetPanelCount > 0 ? "room_panel_presets.json" : "fleet_manifest.rooms");
            roomWayfindingMarkers.Add(marker);
        }

        private void CreateManifestPanelSurfaces(Transform parent, HapaShipInteriorRoom room, int roomIndex, Color accent)
        {
            var definitions = ResolvePanelDefinitions(room, roomIndex);
            if (definitions == null || definitions.Length == 0)
            {
                return;
            }

            var visibleCount = Mathf.Min(5, definitions.Length);
            var rowWidth = (visibleCount - 1) * 1.08f;
            for (var i = 0; i < visibleCount; i++)
            {
                var definition = definitions[i];
                if (definition == null)
                {
                    continue;
                }

                var x = i * 1.08f - rowWidth * 0.5f + 0.18f;
                var surface = GameObject.CreatePrimitive(PrimitiveType.Cube);
                surface.name = "BH_RoomPanelSurface_" + Sanitize(definition.id, i);
                surface.transform.SetParent(parent, false);
                surface.transform.localPosition = new Vector3(x, 0.72f, -2.78f);
                surface.transform.localScale = new Vector3(0.98f, 0.66f, 0.09f);
                AssignMaterial(surface, CreateMaterial("Room Panel Surface", PanelSurfaceColor(definition), accent * 0.2f));

                var renderer = surface.GetComponent<Renderer>();
                if (renderer != null)
                {
                    pulseRenderers.Add(renderer);
                }

                var displayText = BuildPanelSurfaceText(definition);
                var surfaceComponent = surface.AddComponent<HapaRoomPanelSurface>();
                surfaceComponent.Configure(NodeId, definition, displayText);
                roomPanelSurfaces.Add(surfaceComponent);

                var textObject = new GameObject("BH_RoomPanelSurfaceText");
                textObject.transform.SetParent(parent, false);
                textObject.transform.localPosition = new Vector3(x, 0.74f, -2.86f);
                textObject.transform.localRotation = Quaternion.identity;

                var text = textObject.AddComponent<TextMesh>();
                text.text = displayText;
                text.anchor = TextAnchor.MiddleCenter;
                text.alignment = TextAlignment.Center;
                text.fontSize = 20;
                text.characterSize = InteriorPanelSurfaceCharacterSize;
                text.color = accent;
            }
        }

        private RoomPanelDefinition[] ResolvePanelDefinitions(HapaShipInteriorRoom room, int roomIndex)
        {
            var rooms = roomPanelPreset?.rooms;
            if (rooms == null || rooms.Length == 0)
            {
                return Array.Empty<RoomPanelDefinition>();
            }

            var roomName = room?.RoomName;
            var dutyHint = room?.DutyHint;
            for (var i = 0; i < rooms.Length; i++)
            {
                var presetRoom = rooms[i];
                if (presetRoom == null)
                {
                    continue;
                }

                if (Matches(roomName, presetRoom.roomName) || Matches(dutyHint, presetRoom.dutyHint))
                {
                    return presetRoom.panels ?? Array.Empty<RoomPanelDefinition>();
                }
            }

            var clamped = Mathf.Clamp(roomIndex, 0, rooms.Length - 1);
            return rooms[clamped]?.panels ?? Array.Empty<RoomPanelDefinition>();
        }

        private static string BuildPanelSurfaceText(RoomPanelDefinition definition)
        {
            var backing = definition?.backing;
            var target = !string.IsNullOrWhiteSpace(backing?.href)
                ? backing.href
                : !string.IsNullOrWhiteSpace(backing?.command)
                    ? backing.command
                    : backing?.query;

            return Compact(definition?.label, 18) + "\n" +
                   Compact(definition?.group, 18) + " / " + Safe(definition?.commandSafety) + "\n" +
                   Safe(definition?.truthStatus) + " / " + Safe(definition?.kind) + "\n" +
                   Compact(backing?.source, 20) + "\n" +
                   Compact(target, 24);
        }

        private static Color PanelSurfaceColor(RoomPanelDefinition definition)
        {
            var safety = definition?.commandSafety ?? string.Empty;
            if (safety.Equals("forbidden", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.18f, 0.03f, 0.035f, 1f);
            }

            if (safety.Equals("requires_confirmation", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.22f, 0.13f, 0.03f, 1f);
            }

            if (safety.Equals("proposal_only", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.08f, 0.07f, 0.19f, 1f);
            }

            return new Color(0.025f, 0.065f, 0.08f, 1f);
        }

        private static RoomPanelDefinition PrimaryPanel(RoomPanelDefinition[] definitions)
        {
            if (definitions == null || definitions.Length == 0)
            {
                return null;
            }

            for (var i = 0; i < definitions.Length; i++)
            {
                if (definitions[i] != null)
                {
                    return definitions[i];
                }
            }

            return null;
        }

        private static string BuildGroupSummary(RoomPanelDefinition[] definitions)
        {
            if (definitions == null || definitions.Length == 0)
            {
                return "manifest_room";
            }

            var groups = new List<string>();
            for (var i = 0; i < definitions.Length; i++)
            {
                var group = definitions[i]?.group;
                if (string.IsNullOrWhiteSpace(group) || groups.Exists(existing => Matches(existing, group)))
                {
                    continue;
                }

                groups.Add(group);
                if (groups.Count >= 3)
                {
                    break;
                }
            }

            return groups.Count == 0 ? "panel_context" : string.Join("/", groups);
        }

        private static int CountSafePanels(RoomPanelDefinition[] definitions)
        {
            var count = 0;
            if (definitions == null)
            {
                return count;
            }

            for (var i = 0; i < definitions.Length; i++)
            {
                var safety = definitions[i]?.commandSafety;
                if (string.Equals(safety, "read_only", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(safety, "proposal_only", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        private void RefreshTelemetryText()
        {
            if (shipView == null || shipView.Node == null)
            {
                return;
            }

            var node = shipView.Node;
            var state = runtimeState ?? shipView.RuntimeState;
            var summary = BuildSummary(node);
            for (var i = 0; i < telemetryTexts.Count; i++)
            {
                if (telemetryTexts[i] != null)
                {
                    telemetryTexts[i].text = summary;
                }
            }

            if (exteriorLabel != null)
            {
                exteriorLabel.text = state?.liveState != null && !string.IsNullOrWhiteSpace(state.liveState.overall)
                    ? Compact(node.DisplayLabel, 24) + "\n" + Safe(state.liveState.overall) + " / " + Safe(state.liveState.truthStatus)
                    : Compact(node.DisplayLabel, 24) + "\n" + Safe(node.repoHealth?.state) + " / d" + (node.repoHealth?.dirtyCount ?? 0);
            }
        }

        private string BuildSummary(FleetNode node)
        {
            var health = node.repoHealth;
            var stats = node.stats;
            var state = runtimeState ?? shipView?.RuntimeState;

            textBuilder.Clear();
            textBuilder.Append(node.DisplayLabel).Append('\n')
                .Append(Safe(node.shipClass)).Append(" / ").Append(Safe(node.nodeType)).Append('\n')
                .Append("repo ").Append(Safe(node.branch)).Append(" @ ").Append(Short(node.commit)).Append('\n');

            if (state?.liveState != null && !string.IsNullOrWhiteSpace(state.liveState.overall))
            {
                textBuilder.Append("live ").Append(Safe(state.liveState.overall))
                    .Append(" / ").Append(Safe(state.liveState.truthStatus))
                    .Append(" / ").Append(Safe(state.liveState.confidence))
                    .Append('\n');

                var signal = state.PrimaryLiveSignal();
                if (signal != null)
                {
                    textBuilder.Append("signal ").Append(Safe(signal.kind))
                        .Append(" sev ").Append(signal.severity)
                        .Append(" / ").Append(Safe(signal.truthStatus))
                        .Append('\n');
                }

                var duty = state.PrimaryDuty();
                if (duty != null)
                {
                    textBuilder.Append("duty ").Append(Safe(duty.status))
                        .Append(" / ").Append(Safe(duty.commandSafety))
                        .Append('\n');
                }

                var refresh = state.refreshStatus;
                if (refresh != null && !string.IsNullOrWhiteSpace(refresh.freshness))
                {
                    textBuilder.Append("refresh ").Append(Safe(refresh.freshness))
                        .Append(" / next ").Append(ShortTimestamp(refresh.nextRefreshAfter))
                        .Append(" / ").Append(Safe(refresh.commandSafety))
                        .Append('\n');
                }
            }
            else if (health != null)
            {
                textBuilder.Append("health ").Append(Safe(health.state))
                    .Append(" / sev ").Append(health.severity)
                    .Append(" / dirty ").Append(health.dirtyCount)
                    .Append('\n');
            }
            else
            {
                textBuilder.Append("live unknown / no runtime state").Append('\n');
            }

            if (stats != null)
            {
                textBuilder.Append("E").Append(stats.energy)
                    .Append(" A").Append(stats.armor)
                    .Append(" S").Append(stats.sensors)
                    .Append(" M").Append(stats.mass)
                    .Append(" C").Append(stats.complexity)
                    .Append('\n');
            }

            textBuilder.Append("rooms ").Append(node.rooms == null ? 0 : node.rooms.Length)
                .Append(" duties ").Append(node.duties == null ? 0 : node.duties.Length)
                .Append(" panels ").Append(BoundPanelCount)
                .Append(" / backed ").Append(BackedPanelCount)
                .Append('\n');

            AppendOverwatchSummary();
            AppendCrewDutySummary();

            textBuilder.Append("last ").Append(Compact(lastCommandSummary, 44));
            return textBuilder.ToString();
        }

        private void AppendCrewDutySummary()
        {
            if (crewDutyReplay == null)
            {
                textBuilder.Append("crew no replay model").Append('\n');
                return;
            }

            textBuilder.Append("crew ")
                .Append(CrewDutyAssignmentCount)
                .Append("/")
                .Append(CrewSlotCount)
                .Append(" duties / replay ")
                .Append(CrewReplayEventCount)
                .Append(CrewDutySafeReplayOnly ? " / visual" : " / unsafe")
                .Append('\n');

            var duty = PrimaryCrewDuty;
            if (duty != null)
            {
                textBuilder.Append("duty ")
                    .Append(Compact(duty.label, 18))
                    .Append(" / ")
                    .Append(Safe(duty.status))
                    .Append(" / ")
                    .Append(Safe(duty.commandSafety))
                    .Append('\n');
            }

        }

        private void AppendOverwatchSummary()
        {
            if (overwatchEvents == null || overwatchEvents.Length == 0)
            {
                textBuilder.Append("ow no board event bridge").Append('\n');
                return;
            }

            var primary = FindPrimaryOverwatchEvent();
            if (primary == null)
            {
                textBuilder.Append("ow filter none / ")
                    .Append(BuildOverwatchFilterLabel())
                    .Append('\n');
                return;
            }

            textBuilder.Append("ow ")
                .Append(FilteredOverwatchEventCount)
                .Append("/")
                .Append(OverwatchEventCount)
                .Append(" / ")
                .Append(BuildOverwatchFilterLabel())
                .Append('\n')
                .Append(Safe(primary.type))
                .Append(" / ")
                .Append(Safe(primary.actor))
                .Append(" / ")
                .Append(ShortTimestamp(primary.ts))
                .Append(" / ")
                .Append(Compact(primary.DisplayTitle(), 36))
                .Append('\n');
        }

        private void ApplyExteriorLabelVisibility()
        {
            if (exteriorLabelRoot != null)
            {
                exteriorLabelRoot.gameObject.SetActive(!exteriorLabelSuppressed && !exteriorSurfaceSuppressed);
            }
        }

        private void ApplyExteriorSurfaceVisibility()
        {
            if (exteriorSurfaceRoot != null)
            {
                exteriorSurfaceRoot.gameObject.SetActive(!exteriorSurfaceSuppressed);
            }
        }

        private OverwatchEventRecord FindPrimaryOverwatchEvent()
        {
            if (overwatchEvents == null || overwatchEvents.Length == 0)
            {
                return null;
            }

            for (var i = 0; i < overwatchEvents.Length; i++)
            {
                var record = overwatchEvents[i];
                if (MatchesActiveOverwatchFilter(record))
                {
                    return record;
                }
            }

            return null;
        }

        private int CountFilteredOverwatchEvents()
        {
            if (overwatchEvents == null || overwatchEvents.Length == 0)
            {
                return 0;
            }

            var count = 0;
            for (var i = 0; i < overwatchEvents.Length; i++)
            {
                if (MatchesActiveOverwatchFilter(overwatchEvents[i]))
                {
                    count++;
                }
            }

            return count;
        }

        private bool MatchesActiveOverwatchFilter(OverwatchEventRecord record)
        {
            if (record == null)
            {
                return false;
            }

            overwatchFilter ??= new OverwatchEventFilter();
            overwatchFilter.nodeId = NodeId;

            if (!string.IsNullOrWhiteSpace(overwatchFilter.actor) &&
                !string.Equals(record.actor, overwatchFilter.actor, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(overwatchFilter.eventType) &&
                !string.Equals(record.type, overwatchFilter.eventType, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var taskId = !string.IsNullOrWhiteSpace(record.task_id) ? record.task_id : record.payload?.taskId;
            if (!string.IsNullOrWhiteSpace(overwatchFilter.taskId) &&
                !string.Equals(taskId, overwatchFilter.taskId, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(overwatchFilter.reviewState) &&
                !RecordMentionsState(record, overwatchFilter.reviewState))
            {
                return false;
            }

            return true;
        }

        private List<string> CollectFilterValues(string normalizedKind)
        {
            var values = new List<string>();
            if (overwatchEvents == null)
            {
                return values;
            }

            for (var i = 0; i < overwatchEvents.Length; i++)
            {
                var record = overwatchEvents[i];
                if (record == null)
                {
                    continue;
                }

                var value = normalizedKind switch
                {
                    "actor" => record.actor,
                    "type" or "eventtype" => record.type,
                    "task" or "taskid" => !string.IsNullOrWhiteSpace(record.task_id) ? record.task_id : record.payload?.taskId,
                    "state" or "reviewstate" => FirstState(record),
                    _ => string.Empty
                };

                if (string.IsNullOrWhiteSpace(value) || values.Exists(candidate => Matches(candidate, value)))
                {
                    continue;
                }

                values.Add(value);
            }

            return values;
        }

        private string CurrentFilterValue(string normalizedKind)
        {
            overwatchFilter ??= new OverwatchEventFilter();
            return normalizedKind switch
            {
                "actor" => overwatchFilter.actor,
                "type" or "eventtype" => overwatchFilter.eventType,
                "task" or "taskid" => overwatchFilter.taskId,
                "state" or "reviewstate" => overwatchFilter.reviewState,
                _ => string.Empty
            };
        }

        private static string FirstState(OverwatchEventRecord record)
        {
            if (!string.IsNullOrWhiteSpace(record?.payload?.to))
            {
                return record.payload.to;
            }

            if (!string.IsNullOrWhiteSpace(record?.payload?.from))
            {
                return record.payload.from;
            }

            if (!string.IsNullOrWhiteSpace(record?.payload?.truthStatus))
            {
                return record.payload.truthStatus;
            }

            return record?.protocol?.truthStatus ?? string.Empty;
        }

        private string BuildOverwatchFilterLabel()
        {
            overwatchFilter ??= new OverwatchEventFilter();

            var nodeLabel = string.IsNullOrWhiteSpace(NodeId) ? "project" : "node";
            if (!overwatchFilter.HasExplicitFilter)
            {
                return nodeLabel + " recent";
            }

            var label = nodeLabel;
            if (!string.IsNullOrWhiteSpace(overwatchFilter.actor))
            {
                label += " actor " + Compact(overwatchFilter.actor, 12);
            }

            if (!string.IsNullOrWhiteSpace(overwatchFilter.eventType))
            {
                label += " type " + Compact(overwatchFilter.eventType, 14);
            }

            if (!string.IsNullOrWhiteSpace(overwatchFilter.taskId))
            {
                label += " task " + Compact(overwatchFilter.taskId, 16);
            }

            if (!string.IsNullOrWhiteSpace(overwatchFilter.reviewState))
            {
                label += " state " + Compact(overwatchFilter.reviewState, 12);
            }

            return Compact(label, 54);
        }

        private static bool RecordMentionsState(OverwatchEventRecord record, string state)
        {
            return string.Equals(record?.payload?.from, state, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(record?.payload?.to, state, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(record?.payload?.truthStatus, state, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(record?.protocol?.truthStatus, state, StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyPulse(float amount)
        {
            var color = Color.Lerp(panelBaseColor, pulseColor, amount);
            var emission = Color.Lerp(pulseColor * 0.16f, pulseColor, amount);
            for (var i = 0; i < pulseRenderers.Count; i++)
            {
                var renderer = pulseRenderers[i];
                if (renderer == null || renderer.sharedMaterial == null)
                {
                    continue;
                }

                ApplyMaterialColor(renderer.sharedMaterial, color, emission);
            }
        }

        private string ResolveSocketId(HapaShipInteriorRoom room, int index)
        {
            var duty = ResolveDuty(room, index);
            if (!string.IsNullOrWhiteSpace(duty))
            {
                return "node-control-" + Normalize(duty).ToLowerInvariant();
            }

            return "node-control-" + index.ToString("00");
        }

        private string ResolveDuty(HapaShipInteriorRoom room, int index)
        {
            if (!string.IsNullOrWhiteSpace(room?.DutyHint))
            {
                return room.DutyHint;
            }

            var duties = shipView?.Node?.duties;
            if (duties != null && duties.Length > 0)
            {
                return duties[Mathf.Abs(index) % duties.Length];
            }

            return "Crew duty socket";
        }

        private string FormatCommandSummary(HapaCommand command)
        {
            lastCommandUsedReadOnlyDuty = false;
            lastReadOnlyDutyStatus = string.Empty;
            lastReadOnlyDutyId = string.Empty;

            if (command.type == HapaCommandType.CycleOverwatchFilter ||
                command.type == HapaCommandType.ApplyOverwatchFilter ||
                command.type == HapaCommandType.ClearOverwatchFilter)
            {
                return command.type + " / " + Safe(command.filterKind) + " / " + Safe(command.filterValue);
            }

            if (command.type == HapaCommandType.PlayNodeDutyCard)
            {
                var duty = ResolveReadOnlyDutyForCommand();
                if (duty != null)
                {
                    lastCommandUsedReadOnlyDuty = true;
                    lastReadOnlyDutyStatus = duty.status ?? string.Empty;
                    lastReadOnlyDutyId = duty.id ?? string.Empty;
                    return "real duty " + Safe(duty.label) +
                           " / " + Safe(duty.status) +
                           " / " + Compact(duty.outputSummary, 36);
                }
            }

            return command.type + " / " + Safe(command.cardId) + " / " + Safe(command.socketId);
        }

        private ReadOnlyDuty ResolveReadOnlyDutyForCommand()
        {
            var state = runtimeState ?? shipView?.RuntimeState;
            var duty = state?.PrimaryDuty();
            if (duty == null)
            {
                return null;
            }

            return string.Equals(duty.commandSafety, "read_only", StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(duty.truthStatus, "live_observation", StringComparison.OrdinalIgnoreCase)
                ? duty
                : null;
        }

        private void ResolveReferences()
        {
            shipView ??= GetComponent<NodeShipView>();
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
        }

        private void Subscribe()
        {
            if (subscribedToRouter || inputRouter == null)
            {
                return;
            }

            inputRouter.CommandIssued += HandleCommand;
            subscribedToRouter = true;
        }

        private void Unsubscribe()
        {
            if (!subscribedToRouter || inputRouter == null)
            {
                subscribedToRouter = false;
                return;
            }

            inputRouter.CommandIssued -= HandleCommand;
            subscribedToRouter = false;
        }

        private void ClearSurfaces()
        {
            telemetryTexts.Clear();
            pulseRenderers.Clear();
            sockets.Clear();
            roomPanelSurfaces.Clear();
            roomWayfindingMarkers.Clear();
            crewDutyReplayPanels.Clear();
            roomPanelCount = 0;
            exteriorSurfaceRoot = null;
            exteriorLabelRoot = null;
            exteriorLabel = null;

            var child = transform.Find(SurfaceRootName);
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

        private static Color ResolveStatusColor(FleetNode node)
        {
            var health = node?.repoHealth;
            var state = health != null && !string.IsNullOrWhiteSpace(health.state) ? health.state : node?.status;
            var severity = health?.severity ?? 0;
            if (string.IsNullOrWhiteSpace(state))
            {
                return new Color(0.55f, 0.68f, 1f);
            }

            var normalized = state.Trim().ToLowerInvariant();
            if (normalized.Contains("repair") || normalized.Contains("dirty_attention") || normalized.Contains("needs"))
            {
                return severity >= 3 ? new Color(1f, 0.28f, 0.18f) : new Color(1f, 0.66f, 0.16f);
            }

            if (normalized.Contains("dirty") || normalized.Contains("watch"))
            {
                return new Color(0.08f, 0.85f, 1f);
            }

            return normalized switch
            {
                "clean" or "active" or "healthy" or "core" => new Color(0.22f, 1f, 0.58f),
                "offline" or "blocked" or "error" => new Color(1f, 0.2f, 0.24f),
                _ => new Color(0.64f, 0.72f, 1f)
            };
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

            ApplyMaterialColor(material, baseColor, emission);
            return material;
        }

        private static void ApplyMaterialColor(Material material, Color baseColor, Color emission)
        {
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
        }

        private static string Short(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "unknown";
            }

            return value.Length <= 8 ? value : value.Substring(0, 8);
        }

        private static string ShortTimestamp(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "time?";
            }

            return value.Length <= 16 ? value : value.Substring(5, 11);
        }

        private static string Compact(string value, int maxLength)
        {
            var safeValue = Safe(value);
            var limit = Mathf.Max(4, maxLength);
            return safeValue.Length <= limit ? safeValue : safeValue.Substring(0, limit - 3) + "...";
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "unknown" : value;
        }

        private static bool Matches(string left, string right)
        {
            return string.Equals(Normalize(left), Normalize(right), StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Replace("-", string.Empty).Replace("_", string.Empty).Replace(" ", string.Empty).Replace("/", string.Empty).Trim();
        }

        private static int Mod(int value, int modulo)
        {
            return (value % modulo + modulo) % modulo;
        }

        private static string Sanitize(string value, int fallbackIndex)
        {
            var safeValue = Normalize(value);
            return string.IsNullOrWhiteSpace(safeValue) ? fallbackIndex.ToString("00") : safeValue;
        }
    }

    [DisallowMultipleComponent]
    public sealed class HapaRoomWayfindingMarker : MonoBehaviour
    {
        [SerializeField] private string nodeId;
        [SerializeField] private string roomName;
        [SerializeField] private string dutyHint;
        [SerializeField] private string groupSummary;
        [SerializeField] private int presetPanelCount;
        [SerializeField] private int safePanelCount;
        [SerializeField] private string source;

        public string NodeId => nodeId;
        public string RoomName => roomName;
        public string DutyHint => dutyHint;
        public string GroupSummary => groupSummary;
        public int PresetPanelCount => presetPanelCount;
        public int SafePanelCount => safePanelCount;
        public string Source => source;
        public bool IsPresetBacked => presetPanelCount > 0 &&
                                      string.Equals(source, "room_panel_presets.json", StringComparison.OrdinalIgnoreCase);
        public bool HasGroupContext => !string.IsNullOrWhiteSpace(groupSummary) &&
                                       !string.Equals(groupSummary, "manifest_room", StringComparison.OrdinalIgnoreCase);

        public void Configure(
            string node,
            string room,
            string duty,
            string groups,
            int panelCount,
            int safeCount,
            string markerSource)
        {
            nodeId = node ?? string.Empty;
            roomName = room ?? string.Empty;
            dutyHint = duty ?? string.Empty;
            groupSummary = groups ?? string.Empty;
            presetPanelCount = Mathf.Max(0, panelCount);
            safePanelCount = Mathf.Max(0, safeCount);
            source = markerSource ?? string.Empty;
        }
    }

    [DisallowMultipleComponent]
    public sealed class HapaCrewDutyReplayPanel : MonoBehaviour
    {
        [SerializeField] private string nodeId;
        [SerializeField] private string roomName;
        [SerializeField] private string panelId;
        [SerializeField] private string source;
        [SerializeField] private string displayText;
        [SerializeField] private int timelineItemCount;
        [SerializeField] private int evidenceLinkedItemCount;
        [SerializeField] private int truthStatusItemCount;
        [SerializeField] private string commandSafety = "visual_only";
        [SerializeField] private bool jobExecutionEnabled;
        [SerializeField] private bool automationExecutionEnabled;
        [SerializeField] private bool serviceExecutionEnabled;

        public string NodeId => nodeId;
        public string RoomName => roomName;
        public string PanelId => panelId;
        public string Source => source;
        public string DisplayText => displayText;
        public int TimelineItemCount => timelineItemCount;
        public int EvidenceLinkedItemCount => evidenceLinkedItemCount;
        public int TruthStatusItemCount => truthStatusItemCount;
        public string CommandSafety => commandSafety;
        public bool ExecutionAuthorityEnabled => jobExecutionEnabled || automationExecutionEnabled || serviceExecutionEnabled;
        public bool HasEvidenceAndTruth =>
            timelineItemCount > 0 &&
            evidenceLinkedItemCount >= timelineItemCount &&
            truthStatusItemCount >= timelineItemCount;
        public bool IsVisualOnly =>
            !ExecutionAuthorityEnabled &&
            string.Equals(commandSafety, "visual_only", StringComparison.OrdinalIgnoreCase);

        public void Configure(
            string node,
            string room,
            string evidenceSource,
            string renderedText,
            int itemCount,
            int evidenceCount,
            int truthCount)
        {
            nodeId = node ?? string.Empty;
            roomName = room ?? string.Empty;
            panelId = string.IsNullOrWhiteSpace(nodeId)
                ? "crew-duty-replay-timeline-panel"
                : nodeId + "-crew-duty-replay-timeline-panel";
            source = evidenceSource ?? string.Empty;
            displayText = renderedText ?? string.Empty;
            timelineItemCount = Mathf.Max(0, itemCount);
            evidenceLinkedItemCount = Mathf.Max(0, evidenceCount);
            truthStatusItemCount = Mathf.Max(0, truthCount);
            commandSafety = "visual_only";
            jobExecutionEnabled = false;
            automationExecutionEnabled = false;
            serviceExecutionEnabled = false;
        }
    }

    [DisallowMultipleComponent]
    public sealed class HapaRoomPanelSurface : MonoBehaviour
    {
        [SerializeField] private string nodeId;
        [SerializeField] private string panelId;
        [SerializeField] private string label;
        [SerializeField] private string group;
        [SerializeField] private string kind;
        [SerializeField] private string truthStatus;
        [SerializeField] private string commandSafety;
        [SerializeField] private string summary;
        [SerializeField] private string provenance;
        [SerializeField] private string backingType;
        [SerializeField] private string backingSource;
        [SerializeField] private string backingHref;
        [SerializeField] private string backingCommand;
        [SerializeField] private string backingQuery;
        [SerializeField] private string displayText;

        public string NodeId => nodeId;
        public string PanelId => panelId;
        public string Label => label;
        public string Group => group;
        public string Kind => kind;
        public string TruthStatus => truthStatus;
        public string CommandSafety => commandSafety;
        public string Provenance => provenance;
        public string BackingType => backingType;
        public string BackingSource => backingSource;
        public string BackingHref => backingHref;
        public string BackingCommand => backingCommand;
        public string BackingQuery => backingQuery;
        public string DisplayText => displayText;
        public bool IsReadOnlyOrProposal => IsSafeAction(commandSafety);
        public bool HasActionTarget =>
            !string.IsNullOrWhiteSpace(backingHref) ||
            !string.IsNullOrWhiteSpace(backingCommand) ||
            !string.IsNullOrWhiteSpace(backingQuery);
        public bool IsRealLocalBacking =>
            IsReadOnlyOrProposal &&
            HasActionTarget &&
            !string.Equals(backingType, "placeholder", StringComparison.OrdinalIgnoreCase) &&
            (IsLocalHref(backingHref) || IsLocalSource(backingSource) || IsLocalReadOnlyCommand(backingCommand));
        public bool CanOpenBacking =>
            IsReadOnlyOrProposal &&
            !string.IsNullOrWhiteSpace(backingHref) &&
            IsLocalHref(backingHref);

        public void Configure(string node, RoomPanelDefinition definition, string renderedText)
        {
            nodeId = node ?? string.Empty;
            panelId = definition?.id ?? string.Empty;
            label = definition?.label ?? string.Empty;
            group = definition?.group ?? string.Empty;
            kind = definition?.kind ?? string.Empty;
            truthStatus = definition?.truthStatus ?? string.Empty;
            commandSafety = definition?.commandSafety ?? string.Empty;
            summary = definition?.summary ?? string.Empty;
            provenance = definition?.provenance ?? string.Empty;
            backingType = definition?.backing?.type ?? string.Empty;
            backingSource = definition?.backing?.source ?? string.Empty;
            backingHref = definition?.backing?.href ?? string.Empty;
            backingCommand = definition?.backing?.command ?? string.Empty;
            backingQuery = definition?.backing?.query ?? string.Empty;
            displayText = renderedText ?? string.Empty;
        }

        public void OpenBacking()
        {
            if (!CanOpenBacking)
            {
                return;
            }

            Application.OpenURL(ToOpenUrl(backingHref));
        }

        private void OnMouseDown()
        {
            OpenBacking();
        }

        private static bool IsSafeAction(string safety)
        {
            return string.Equals(safety, "read_only", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(safety, "proposal_only", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsLocalHref(string href)
        {
            if (string.IsNullOrWhiteSpace(href))
            {
                return false;
            }

            var value = href.Trim();
            return value.StartsWith("http://127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                   value.StartsWith("http://localhost", StringComparison.OrdinalIgnoreCase) ||
                   value.StartsWith("file://", StringComparison.OrdinalIgnoreCase) ||
                   Path.IsPathRooted(value);
        }

        private static bool IsLocalSource(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return false;
            }

            var value = source.Trim();
            return value.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ||
                   value.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ||
                   value.Contains("hapa-overwatch-kanban", StringComparison.OrdinalIgnoreCase) ||
                   value.Contains("hapa-phone-deck-bridge", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsLocalReadOnlyCommand(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                return false;
            }

            var value = command.Trim().ToLowerInvariant();
            return value.StartsWith("python3 hapa-fleet-compiler/") &&
                   (value.Contains(" --check") || value.Contains(" --dry-run"));
        }

        private static string ToOpenUrl(string href)
        {
            if (string.IsNullOrWhiteSpace(href))
            {
                return string.Empty;
            }

            var value = href.Trim();
            if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }

            try
            {
                return new Uri(value).AbsoluteUri;
            }
            catch (UriFormatException)
            {
                return value;
            }
        }
    }

    [DisallowMultipleComponent]
    public sealed class HapaNodeControlSocket : MonoBehaviour
    {
        [SerializeField] private string nodeId;
        [SerializeField] private string socketId;
        [SerializeField] private string duty;
        [SerializeField] private string roomName;
        [SerializeField] private Color idleColor = new Color(0.06f, 0.18f, 0.22f, 1f);
        [SerializeField] private Color activeColor = new Color(0.28f, 1f, 0.68f, 1f);
        [SerializeField] private float pulseDuration = 1.25f;

        private Renderer socketRenderer;
        private float pulseRemaining;

        public string NodeId => nodeId;
        public string SocketId => socketId;
        public string Duty => duty;
        public string RoomName => roomName;

        private void Awake()
        {
            socketRenderer ??= GetComponent<Renderer>();
        }

        private void Update()
        {
            if (pulseRemaining <= 0f)
            {
                return;
            }

            pulseRemaining = Mathf.Max(0f, pulseRemaining - Time.unscaledDeltaTime);
            var amount = Mathf.Clamp01(pulseRemaining / Mathf.Max(0.01f, pulseDuration));
            ApplyColor(Color.Lerp(idleColor, activeColor, amount), Color.Lerp(activeColor * 0.18f, activeColor, amount));
        }

        public void Configure(string node, string socket, string dutyName, string room)
        {
            nodeId = node ?? string.Empty;
            socketId = socket ?? string.Empty;
            duty = dutyName ?? string.Empty;
            roomName = room ?? string.Empty;
            socketRenderer ??= GetComponent<Renderer>();
            ApplyColor(idleColor, activeColor * 0.18f);
        }

        public bool MatchesSocket(string candidate)
        {
            return string.Equals(Normalize(candidate), Normalize(socketId), StringComparison.OrdinalIgnoreCase);
        }

        public void Pulse(Color color)
        {
            activeColor = color;
            pulseRemaining = pulseDuration;
            ApplyColor(activeColor, activeColor);
        }

        private void ApplyColor(Color baseColor, Color emission)
        {
            if (socketRenderer == null || socketRenderer.sharedMaterial == null)
            {
                return;
            }

            var material = socketRenderer.sharedMaterial;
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
        }

        private static string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Replace("-", string.Empty).Replace("_", string.Empty).Replace(" ", string.Empty).Replace("/", string.Empty).Trim();
        }
    }
}
