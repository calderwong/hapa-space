using System;
using System.Collections.Generic;
using HapaBlackHorizon.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace HapaBlackHorizon.Interaction
{
    public enum HapaCommandType
    {
        SelectShip,
        CycleShip,
        FocusSelectedShip,
        Cancel,
        Recenter,
        PlaySafeDutyCard,
        PlayNodeDutyCard,
        ToggleInterior,
        EnterInterior,
        SetInteriorCameraPose,
        ExitInterior,
        CycleOverwatchFilter,
        ApplyOverwatchFilter,
        ClearOverwatchFilter,
        RequestAuthorizedAction
    }

    public enum HapaCommandSource
    {
        KeyboardMouse,
        PhoneBridge,
        WebSocketBridge,
        UI,
        Demo,
        External
    }

    [Serializable]
    public struct HapaCommand
    {
        public string commandId;
        public HapaCommandType type;
        public HapaCommandSource source;
        public string targetId;
        public string cardId;
        public string socketId;
        public int direction;
        public Vector2 screenPosition;
        public string provenance;
        public string filterKind;
        public string filterValue;
        public string operationId;
        public string authorityGrantId;
        public string confirmationState;
        public string authorityResult;
        public string redactedProvenance;
        public string orientationMode;
        public string controlIntent;
        public string motionSource;
        public string motionPermission;
        public bool motionSensorActive;
        public float motionYaw;
        public float motionPitch;
        public float motionRoll;
        public float motionX;
        public float motionY;
        public float motionZ;
        public string motionUpdatedAt;
        public string motionPrivacy;
        public string sessionCode;

        public static HapaCommand Create(
            HapaCommandType type,
            HapaCommandSource source,
            string targetId = "",
            string cardId = "",
            string socketId = "",
            int direction = 0,
            string provenance = "",
            string filterKind = "",
            string filterValue = "",
            string operationId = "",
            string authorityGrantId = "",
            string confirmationState = "",
            string authorityResult = "",
            string redactedProvenance = "",
            string orientationMode = "",
            string controlIntent = "",
            string motionSource = "",
            string motionPermission = "",
            bool motionSensorActive = false,
            float motionYaw = 0f,
            float motionPitch = 0f,
            float motionRoll = 0f,
            float motionX = 0f,
            float motionY = 0f,
            float motionZ = 0f,
            string motionUpdatedAt = "",
            string motionPrivacy = "",
            string sessionCode = "",
            string commandId = "")
        {
            return new HapaCommand
            {
                commandId = commandId,
                type = type,
                source = source,
                targetId = targetId,
                cardId = cardId,
                socketId = socketId,
                direction = direction,
                provenance = provenance,
                filterKind = filterKind,
                filterValue = filterValue,
                operationId = operationId,
                authorityGrantId = authorityGrantId,
                confirmationState = confirmationState,
                authorityResult = authorityResult,
                redactedProvenance = redactedProvenance,
                orientationMode = orientationMode,
                controlIntent = controlIntent,
                motionSource = motionSource,
                motionPermission = motionPermission,
                motionSensorActive = motionSensorActive,
                motionYaw = motionYaw,
                motionPitch = motionPitch,
                motionRoll = motionRoll,
                motionX = motionX,
                motionY = motionY,
                motionZ = motionZ,
                motionUpdatedAt = motionUpdatedAt,
                motionPrivacy = motionPrivacy,
                sessionCode = sessionCode
            };
        }
    }

    [Serializable]
    public sealed class HapaCommandUnityEvent : UnityEvent<HapaCommand>
    {
    }

    [Serializable]
    public sealed class HapaPhoneCommandEnvelope
    {
        public string commandId;
        public string createdAt;
        public string command;
        public string targetId;
        public string cardId;
        public string socketId;
        public int direction;
        public Vector2 screenPosition;
        public string provenance;
        public string orientationMode;
        public string controlIntent;
        public HapaPhoneMotionEnvelope motion;
        public string motionPrivacy;
        public string sessionCode;
        public string filterKind;
        public string filterValue;
        public string operationId;
        public string authorityGrantId;
        public string confirmationState;
        public string authorityResult;
        public string redactedProvenance;
    }

    [Serializable]
    public sealed class HapaPhoneMotionEnvelope
    {
        public string source;
        public string permission;
        public bool sensorActive;
        public float yaw;
        public float pitch;
        public float roll;
        public float x;
        public float y;
        public float z;
        public string updatedAt;
    }

    [DisallowMultipleComponent]
    public sealed class HapaInputRouter : MonoBehaviour
    {
        private const string DefaultTelemetryTargetId = "hapa-overwatch-kanban";
        private const string DefaultTelemetryCardId = "overwatch-pulse";
        private const string DefaultTelemetrySocketId = "node-control-kanban-command";
        private const string DefaultQuestTaskTargetId = "hapa-open-tasks-node";
        private const string DefaultQuestTaskSocketId = "node-control-open-tasks-command";
        private const string DefaultLoreArchiveTargetId = "hapa-lore-node";
        private const string DefaultLoreArchiveTaskId = "bh9-ship-04-lore-interior-panels";
        private const string DefaultLoreArchiveSocketId = "node-control-lore-command";
        private const string DefaultAvatarFoundryTargetId = "hapa-avatar-node";
        private const string DefaultAvatarFoundryTaskId = "bh9-ship-05-avatar-interior-panels";
        private const string DefaultAvatarFoundrySocketId = "node-control-avatar-command";
        private const string DefaultAholoObservatoryTargetId = "hapa-aholo-viewer";
        private const string DefaultAholoObservatoryTaskId = "bh9-ship-06-aholo-interior-panels";
        private const string DefaultAholoObservatorySocketId = "node-control-aholo-command";
        private const string DefaultNodeDutyCardId = "node-duty-pulse";
        private const string DefaultNodeDutySocketId = "node-control-duty";
        private const int MaxProcessedBridgeCommandIds = 96;
        private const string LocalProvenance =
            "Green interaction skeleton command. Visual/demo only; no repo mutation or runtime health check performed.";

        [Header("Runtime Wiring")]
        [SerializeField] private Camera raycastCamera;
        [SerializeField] private ShipSelectionController selectionController;
        [SerializeField] private RepoStateHud repoStateHud;
        [SerializeField] private NodeCardPanel nodeCardPanel;
        [SerializeField] private ShipFocusCamera focusCamera;
        [SerializeField] private HapaShipInteriorNavigator interiorNavigator;

        [Header("Local Input")]
        [SerializeField] private bool enableKeyboardMouse = true;
        [SerializeField] private LayerMask selectableLayers = ~0;
        [SerializeField] private float raycastDistance = 2000f;
        [SerializeField] private Key cycleNextKey = Key.N;
        [SerializeField] private Key cyclePreviousKey = Key.P;
        [SerializeField] private Key focusKey = Key.F;
        [SerializeField] private Key recenterKey = Key.R;
        [SerializeField] private Key cancelKey = Key.Escape;
        [SerializeField] private Key safeDutyKey = Key.T;
        [SerializeField] private Key selectedNodeDutyKey = Key.C;
        [SerializeField] private Key cycleActorFilterKey = Key.Y;
        [SerializeField] private Key cycleTypeFilterKey = Key.U;
        [SerializeField] private Key cycleTaskFilterKey = Key.J;
        [SerializeField] private Key cycleStateFilterKey = Key.K;
        [SerializeField] private Key clearFilterKey = Key.L;

        [Header("Default Duty Card")]
        [SerializeField] private string defaultDutyTargetId = DefaultTelemetryTargetId;
        [SerializeField] private string defaultDutyCardId = DefaultTelemetryCardId;
        [SerializeField] private string defaultDutySocketId = DefaultTelemetrySocketId;
        [SerializeField] private string defaultNodeDutyCardId = DefaultNodeDutyCardId;
        [SerializeField] private string defaultNodeDutySocketId = DefaultNodeDutySocketId;

        [Header("Events")]
        [SerializeField] private HapaCommandUnityEvent onCommand = new HapaCommandUnityEvent();

        private readonly List<NodeShipView> ships = new List<NodeShipView>();
        private readonly HashSet<string> processedBridgeCommandIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly Queue<string> processedBridgeCommandIdOrder = new Queue<string>();
        private NodeShipView selectedShip;

        public event Action<HapaCommand> CommandIssued;

        public IReadOnlyList<NodeShipView> Ships => ships;
        public NodeShipView SelectedShip => selectedShip;
        public HapaCommandUnityEvent OnCommand => onCommand;

        private void Awake()
        {
            ResolveReferences();
            RefreshShipsFromScene();
        }

        private void Update()
        {
            if (!enableKeyboardMouse)
            {
                return;
            }

            PollMouse();
            PollKeyboard();
        }

        public void RefreshShipsFromScene()
        {
            ships.Clear();

            var foundShips = FindObjectsByType<NodeShipView>(FindObjectsInactive.Exclude);
            for (var i = 0; i < foundShips.Length; i++)
            {
                if (foundShips[i] != null)
                {
                    ships.Add(foundShips[i]);
                }
            }

            selectionController?.RegisterShips(ships);

            if (selectedShip == null && selectionController != null)
            {
                selectedShip = selectionController.SelectedShip;
            }
        }

        public void SelectShip(NodeShipView ship)
        {
            if (ship == null)
            {
                return;
            }

            var command = HapaCommand.Create(
                HapaCommandType.SelectShip,
                HapaCommandSource.UI,
                ShipId(ship),
                provenance: LocalProvenance);

            Execute(command);
        }

        public void CycleShip(int direction)
        {
            Execute(HapaCommand.Create(
                HapaCommandType.CycleShip,
                HapaCommandSource.UI,
                ShipId(selectedShip),
                direction: direction,
                provenance: LocalProvenance));
        }

        public void FocusSelectedShip()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.FocusSelectedShip,
                HapaCommandSource.UI,
                ShipId(selectedShip),
                provenance: LocalProvenance));
        }

        public void Recenter()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.Recenter,
                HapaCommandSource.UI,
                ShipId(selectedShip),
                provenance: LocalProvenance));
        }

        public void ToggleInterior()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.ToggleInterior,
                HapaCommandSource.UI,
                ShipId(selectedShip),
                provenance: "Toggle selected Hapa ship interior from local UI. Runtime camera/state only; no scene or prefab mutation."));
        }

        public void EnterInterior()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.EnterInterior,
                HapaCommandSource.UI,
                ShipId(selectedShip),
                provenance: "Enter selected Hapa ship interior from local UI. Runtime camera/state only; no scene or prefab mutation."));
        }

        public void ExitInterior()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.ExitInterior,
                HapaCommandSource.UI,
                ShipId(selectedShip),
                provenance: "Exit selected Hapa ship interior from local UI. Runtime camera/state only; no scene or prefab mutation."));
        }

        public void Cancel()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.Cancel,
                HapaCommandSource.UI,
                ShipId(selectedShip),
                provenance: LocalProvenance));
        }

        public void PlayDefaultSafeDutyCard()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.PlaySafeDutyCard,
                HapaCommandSource.UI,
                ResolveDefaultDutyTargetId(),
                ResolveDefaultDutyCardId(),
                ResolveDefaultDutySocketId(),
                provenance: "Telemetry Patrol requested from local UI. Safe visual duty only; live telemetry not checked."));
        }

        public void PlaySelectedNodeDutyCard()
        {
            var targetShip = ResolveCurrentShip();
            Execute(HapaCommand.Create(
                HapaCommandType.PlayNodeDutyCard,
                HapaCommandSource.UI,
                ShipId(targetShip),
                ResolveDefaultNodeDutyCardId(),
                ResolveNodeDutySocketId(targetShip),
                provenance: "Selected node duty pulse requested from local UI. Visual control/telemetry proof only; no repository or service mutation performed."));
        }

        public void CycleSelectedOverwatchFilter(string filterKind, int direction = 1)
        {
            Execute(HapaCommand.Create(
                HapaCommandType.CycleOverwatchFilter,
                HapaCommandSource.UI,
                ShipId(ResolveCurrentShip()),
                direction: direction,
                provenance: "Selected node Overwatch filter cycle requested from local UI. Read-only board view only.",
                filterKind: filterKind));
        }

        public void ApplySelectedOverwatchFilter(string filterKind, string filterValue)
        {
            Execute(HapaCommand.Create(
                HapaCommandType.ApplyOverwatchFilter,
                HapaCommandSource.UI,
                ShipId(ResolveCurrentShip()),
                provenance: "Selected node Overwatch filter apply requested from local UI. Read-only board view only.",
                filterKind: filterKind,
                filterValue: filterValue));
        }

        public void ClearSelectedOverwatchFilter()
        {
            Execute(HapaCommand.Create(
                HapaCommandType.ClearOverwatchFilter,
                HapaCommandSource.UI,
                ShipId(ResolveCurrentShip()),
                provenance: "Selected node Overwatch filters cleared from local UI. Read-only board view only."));
        }

        public bool SubmitPhoneCommand(
            string command,
            string targetId = "",
            string cardId = "",
            string socketId = "",
            int direction = 0,
            string provenance = "",
            string filterKind = "",
            string filterValue = "",
            string operationId = "",
            string authorityGrantId = "",
            string confirmationState = "",
            string authorityResult = "",
            string redactedProvenance = "")
        {
            return SubmitBridgeCommand(
                HapaCommandSource.PhoneBridge,
                command,
                targetId,
                cardId,
                socketId,
                direction,
                provenance,
                "Phone bridge command placeholder. Source session not authenticated in MVP skeleton.",
                filterKind,
                filterValue,
                operationId,
                authorityGrantId,
                confirmationState,
                authorityResult,
                redactedProvenance);
        }

        public bool SubmitWebSocketCommand(
            string command,
            string targetId = "",
            string cardId = "",
            string socketId = "",
            int direction = 0,
            string provenance = "",
            string filterKind = "",
            string filterValue = "",
            string operationId = "",
            string authorityGrantId = "",
            string confirmationState = "",
            string authorityResult = "",
            string redactedProvenance = "")
        {
            return SubmitBridgeCommand(
                HapaCommandSource.WebSocketBridge,
                command,
                targetId,
                cardId,
                socketId,
                direction,
                provenance,
                "WebSocket bridge command placeholder. Safe MVP lane only; no repository or service mutation performed.",
                filterKind,
                filterValue,
                operationId,
                authorityGrantId,
                confirmationState,
                authorityResult,
                redactedProvenance);
        }

        private bool SubmitBridgeCommand(
            HapaCommandSource source,
            string command,
            string targetId,
            string cardId,
            string socketId,
            int direction,
            string provenance,
            string fallbackProvenance,
            string filterKind = "",
            string filterValue = "",
            string operationId = "",
            string authorityGrantId = "",
            string confirmationState = "",
            string authorityResult = "",
            string redactedProvenance = "",
            string orientationMode = "",
            string controlIntent = "",
            HapaPhoneMotionEnvelope motion = null,
            string motionPrivacy = "",
            string sessionCode = "",
            string commandId = "")
        {
            if (!TryParseCommand(command, out var commandType))
            {
                Debug.LogWarning($"HapaInputRouter rejected unknown bridge command '{command}'.", this);
                return false;
            }

            if (commandType == HapaCommandType.CycleShip && direction == 0)
            {
                direction = ResolveCycleDirection(command);
            }

            if (commandType == HapaCommandType.CycleOverwatchFilter && direction == 0)
            {
                direction = ResolveCycleDirection(command);
            }

            ApplyBoardNavigationDefaults(command, commandType, ref targetId, ref cardId, ref socketId, ref filterKind, ref filterValue);

            Execute(HapaCommand.Create(
                commandType,
                source,
                targetId,
                cardId,
                socketId,
                direction,
                string.IsNullOrWhiteSpace(provenance) ? fallbackProvenance : provenance,
                filterKind,
                filterValue,
                operationId,
                authorityGrantId,
                confirmationState,
                authorityResult,
                redactedProvenance,
                orientationMode,
                controlIntent,
                motion?.source ?? string.Empty,
                motion?.permission ?? string.Empty,
                motion != null && motion.sensorActive,
                motion?.yaw ?? 0f,
                motion?.pitch ?? 0f,
                motion?.roll ?? 0f,
                motion?.x ?? 0f,
                motion?.y ?? 0f,
                motion?.z ?? 0f,
                motion?.updatedAt ?? string.Empty,
                motionPrivacy,
                sessionCode,
                commandId));
            return true;
        }

        public bool SubmitJsonCommand(string json)
        {
            return SubmitJsonCommand(json, HapaCommandSource.PhoneBridge);
        }

        public bool SubmitWebSocketJsonCommand(string json)
        {
            return SubmitJsonCommand(json, HapaCommandSource.WebSocketBridge);
        }

        public bool SubmitJsonCommand(string json, HapaCommandSource source)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            HapaPhoneCommandEnvelope envelope;
            try
            {
                envelope = JsonUtility.FromJson<HapaPhoneCommandEnvelope>(json);
            }
            catch (ArgumentException exception)
            {
                Debug.LogWarning($"HapaInputRouter could not parse command JSON: {exception.Message}", this);
                return false;
            }

            if (envelope == null)
            {
                return false;
            }

            if (HasProcessedBridgeCommand(envelope.commandId))
            {
                Debug.Log($"HapaInputRouter skipped duplicate bridge command '{envelope.commandId}'.", this);
                return true;
            }

            var accepted = SubmitBridgeCommand(
                source,
                envelope.command,
                envelope.targetId,
                envelope.cardId,
                envelope.socketId,
                envelope.direction,
                envelope.provenance,
                source == HapaCommandSource.WebSocketBridge
                    ? "WebSocket bridge command. Safe MVP lane only; no repository or service mutation performed."
                    : "Phone bridge command placeholder. Source session not authenticated in MVP skeleton.",
                envelope.filterKind,
                envelope.filterValue,
                envelope.operationId,
                envelope.authorityGrantId,
                envelope.confirmationState,
                envelope.authorityResult,
                envelope.redactedProvenance,
                envelope.orientationMode,
                envelope.controlIntent,
                envelope.motion,
                envelope.motionPrivacy,
                envelope.sessionCode,
                envelope.commandId);

            if (accepted)
            {
                RememberProcessedBridgeCommand(envelope.commandId);
            }

            return accepted;
        }

        public void Execute(HapaCommand command)
        {
            ResolveReferences();
            ApplyCommandDefaults(ref command);

            if (string.IsNullOrWhiteSpace(command.provenance))
            {
                command.provenance = LocalProvenance;
            }

            switch (command.type)
            {
                case HapaCommandType.SelectShip:
                    SelectById(command.targetId);
                    break;
                case HapaCommandType.CycleShip:
                    SelectRelative(command.direction == 0 ? 1 : command.direction);
                    break;
                case HapaCommandType.FocusSelectedShip:
                case HapaCommandType.Recenter:
                    SelectCommandTargetIfPresent(command.targetId);
                    ExitInteriorForExteriorRoute(command.type.ToString());
                    focusCamera?.Focus(selectedShip);
                    break;
                case HapaCommandType.ToggleInterior:
                    SelectCommandTargetIfPresent(command.targetId);
                    interiorNavigator?.ToggleSelectedInterior();
                    break;
                case HapaCommandType.EnterInterior:
                    SelectCommandTargetIfPresent(command.targetId);
                    var interiorShip = ResolveCurrentShip();
                    if (interiorShip != null)
                    {
                        interiorNavigator?.EnterShip(interiorShip);
                    }
                    break;
                case HapaCommandType.SetInteriorCameraPose:
                    SelectCommandTargetIfPresent(command.targetId);
                    var cameraShip = ResolveCurrentShip();
                    if (interiorNavigator == null || !interiorNavigator.ApplyPhoneCameraPose(command, cameraShip))
                    {
                        Debug.LogWarning("HapaInputRouter could not apply phone interior camera pose because no walkable interior target was available.", this);
                    }
                    break;
                case HapaCommandType.ExitInterior:
                    interiorNavigator?.ExitInterior();
                    break;
                case HapaCommandType.Cancel:
                    nodeCardPanel?.Hide();
                    break;
                case HapaCommandType.PlaySafeDutyCard:
                case HapaCommandType.PlayNodeDutyCard:
                    SelectCommandTargetIfPresent(command.targetId);
                    var dutyTelemetry = ResolveTargetTelemetry(command.targetId);
                    if (dutyTelemetry != null)
                    {
                        nodeCardPanel?.Show(dutyTelemetry.ShipView);
                    }
                    break;
                case HapaCommandType.CycleOverwatchFilter:
                    CycleOverwatchFilter(command);
                    break;
                case HapaCommandType.ApplyOverwatchFilter:
                    ApplyOverwatchFilter(command);
                    break;
                case HapaCommandType.ClearOverwatchFilter:
                    ClearOverwatchFilter(command);
                    break;
                case HapaCommandType.RequestAuthorizedAction:
                    RecordAuthorizedActionRequest(command);
                    break;
            }

            CommandIssued?.Invoke(command);
            onCommand.Invoke(command);
        }

        private void PollMouse()
        {
            var mouse = Mouse.current;
            var cameraForRay = raycastCamera != null ? raycastCamera : Camera.main;

            if (mouse == null || cameraForRay == null || !mouse.leftButton.wasPressedThisFrame)
            {
                return;
            }

            var screenPosition = mouse.position.ReadValue();
            var ray = cameraForRay.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out var hit, raycastDistance, selectableLayers, QueryTriggerInteraction.Collide))
            {
                return;
            }

            var ship = hit.collider.GetComponentInParent<NodeShipView>();
            if (ship == null)
            {
                return;
            }

            var command = HapaCommand.Create(
                HapaCommandType.SelectShip,
                HapaCommandSource.KeyboardMouse,
                ShipId(ship),
                provenance: LocalProvenance);
            command.screenPosition = screenPosition;
            Execute(command);
        }

        private void PollKeyboard()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (WasPressed(keyboard, cycleNextKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.CycleShip, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), direction: 1, provenance: LocalProvenance));
            }

            if (WasPressed(keyboard, cyclePreviousKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.CycleShip, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), direction: -1, provenance: LocalProvenance));
            }

            if (WasPressed(keyboard, focusKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.FocusSelectedShip, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), provenance: LocalProvenance));
            }

            if (WasPressed(keyboard, recenterKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.Recenter, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), provenance: LocalProvenance));
            }

            if (WasPressed(keyboard, cancelKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.Cancel, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), provenance: LocalProvenance));
            }

            if (WasPressed(keyboard, safeDutyKey))
            {
                Execute(HapaCommand.Create(
                    HapaCommandType.PlaySafeDutyCard,
                    HapaCommandSource.KeyboardMouse,
                    ResolveDefaultDutyTargetId(),
                    ResolveDefaultDutyCardId(),
                    ResolveDefaultDutySocketId(),
                    provenance: "Telemetry Patrol requested from keyboard. Safe visual duty only; live telemetry not checked."));
            }

            if (WasPressed(keyboard, selectedNodeDutyKey))
            {
                var targetShip = ResolveCurrentShip();
                Execute(HapaCommand.Create(
                    HapaCommandType.PlayNodeDutyCard,
                    HapaCommandSource.KeyboardMouse,
                    ShipId(targetShip),
                    ResolveDefaultNodeDutyCardId(),
                    ResolveNodeDutySocketId(targetShip),
                    provenance: "Selected node duty pulse requested from keyboard. Visual control/telemetry proof only; no repository or service mutation performed."));
            }

            if (WasPressed(keyboard, cycleActorFilterKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.CycleOverwatchFilter, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), direction: 1, provenance: "Cycle actor filter from keyboard. Read-only board view only.", filterKind: "actor"));
            }

            if (WasPressed(keyboard, cycleTypeFilterKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.CycleOverwatchFilter, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), direction: 1, provenance: "Cycle event type filter from keyboard. Read-only board view only.", filterKind: "type"));
            }

            if (WasPressed(keyboard, cycleTaskFilterKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.CycleOverwatchFilter, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), direction: 1, provenance: "Cycle task filter from keyboard. Read-only board view only.", filterKind: "task"));
            }

            if (WasPressed(keyboard, cycleStateFilterKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.CycleOverwatchFilter, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), direction: 1, provenance: "Cycle review-state filter from keyboard. Read-only board view only.", filterKind: "state"));
            }

            if (WasPressed(keyboard, clearFilterKey))
            {
                Execute(HapaCommand.Create(HapaCommandType.ClearOverwatchFilter, HapaCommandSource.KeyboardMouse, ShipId(selectedShip), provenance: "Clear Overwatch filters from keyboard. Read-only board view only."));
            }
        }

        private void SelectById(string targetId)
        {
            if (ships.Count == 0)
            {
                RefreshShipsFromScene();
            }

            var ship = FindShip(targetId);
            if (ship == null && ships.Count > 0)
            {
                ship = ships[0];
            }

            SetSelected(ship);
        }

        private void SelectRelative(int direction)
        {
            if (ships.Count == 0)
            {
                RefreshShipsFromScene();
            }

            if (ships.Count == 0)
            {
                return;
            }

            var currentIndex = selectedShip == null ? -1 : ships.IndexOf(selectedShip);
            var nextIndex = Mod(currentIndex + direction, ships.Count);
            SetSelected(ships[nextIndex]);
        }

        private void SetSelected(NodeShipView ship)
        {
            if (ship == null)
            {
                return;
            }

            ExitInteriorBeforeSelectingDifferentShip(ship);
            selectedShip = ship;
            selectionController?.Select(ship);
            repoStateHud?.SetSelected(ship);
            nodeCardPanel?.Show(ship);
        }

        private void SelectCommandTargetIfPresent(string targetId)
        {
            var ship = FindShip(targetId);
            if (ship != null)
            {
                SetSelected(ship);
            }
        }

        private void ExitInteriorBeforeSelectingDifferentShip(NodeShipView nextShip)
        {
            if (interiorNavigator == null || !interiorNavigator.IsInsideInterior || nextShip == null)
            {
                return;
            }

            var activeInteriorShip = interiorNavigator.ActiveInteriorShip;
            if (activeInteriorShip == null || activeInteriorShip == nextShip)
            {
                return;
            }

            Debug.Log(
                $"HapaInputRouter exiting active interior '{ShipId(activeInteriorShip)}' before selecting '{ShipId(nextShip)}'.",
                this);
            interiorNavigator.ExitInterior();
        }

        private void ExitInteriorForExteriorRoute(string routeReason)
        {
            if (interiorNavigator == null || !interiorNavigator.IsInsideInterior)
            {
                return;
            }

            var activeInteriorShip = interiorNavigator.ActiveInteriorShip;
            Debug.Log(
                $"HapaInputRouter exiting active interior '{ShipId(activeInteriorShip)}' for exterior route '{routeReason}'.",
                this);
            interiorNavigator.ExitInterior();
        }

        private bool CycleOverwatchFilter(HapaCommand command)
        {
            var telemetry = ResolveTargetTelemetry(command.targetId);
            if (telemetry == null)
            {
                Debug.LogWarning("HapaInputRouter could not cycle Overwatch filter because no target telemetry surface was found.", this);
                return false;
            }

            var filterKind = ResolveFilterKind(command);
            var applied = telemetry.CycleOverwatchFilter(filterKind, command.direction == 0 ? 1 : command.direction);
            if (!applied && IsQuestTaskTarget(command) && Matches(filterKind, "task"))
            {
                applied = telemetry.ApplyOverwatchFilter("state", "in_progress");
                if (applied)
                {
                    Debug.Log(
                        "HapaInputRouter used cached Quest task focus fallback because no live Quest Keeper task list is available. Visual-only; no task mutation performed.",
                        this);
                }
            }

            if (!applied && IsLoreBrowseTarget(command) && Matches(filterKind, "task"))
            {
                applied = telemetry.ApplyOverwatchFilter("task", ResolveLoreBrowseFilterValue(Normalize(command.cardId)));
                if (applied)
                {
                    Debug.Log(
                        "HapaInputRouter used cached Lore archive panel focus fallback because no live Lore panel list is available. Visual-only; no canon or source mutation performed.",
                        this);
                }
            }

            if (!applied && IsAvatarFoundryTarget(command) && Matches(filterKind, "task"))
            {
                applied = telemetry.ApplyOverwatchFilter("task", ResolveAvatarFoundryFilterValue(Normalize(command.cardId)));
                if (applied)
                {
                    Debug.Log(
                        "HapaInputRouter used cached Avatar Foundry panel focus fallback because no live Avatar panel list is available. Visual-only; no avatar asset mutation performed.",
                        this);
                }
            }

            if (!applied && IsAholoObservatoryTarget(command) && Matches(filterKind, "task"))
            {
                applied = telemetry.ApplyOverwatchFilter("task", ResolveAholoObservatoryFilterValue(Normalize(command.cardId)));
                if (applied)
                {
                    Debug.Log(
                        "HapaInputRouter used cached Aholo Observatory panel focus fallback because no live Aholo viewer panel list is available. Visual-only; no splat asset, source, token, or publication mutation performed.",
                        this);
                }
            }

            if (!applied)
            {
                Debug.LogWarning($"HapaInputRouter could not cycle Overwatch filter '{filterKind}' for '{telemetry.NodeId}'.", this);
            }

            nodeCardPanel?.Show(telemetry.ShipView);
            return applied;
        }

        private static bool IsQuestTaskTarget(HapaCommand command)
        {
            return Matches(command.targetId, DefaultQuestTaskTargetId) ||
                   Normalize(command.cardId).ToLowerInvariant().Contains("quest") ||
                   Normalize(command.socketId).ToLowerInvariant().Contains("opentasks");
        }

        private static bool IsLoreBrowseTarget(HapaCommand command)
        {
            return Matches(command.targetId, DefaultLoreArchiveTargetId) ||
                   Normalize(command.cardId).ToLowerInvariant().Contains("lore") ||
                   Normalize(command.socketId).ToLowerInvariant().Contains("lore");
        }

        private static bool IsAvatarFoundryTarget(HapaCommand command)
        {
            return Matches(command.targetId, DefaultAvatarFoundryTargetId) ||
                   Normalize(command.cardId).ToLowerInvariant().Contains("avatar") ||
                   Normalize(command.socketId).ToLowerInvariant().Contains("avatar");
        }

        private static bool IsAholoObservatoryTarget(HapaCommand command)
        {
            return Matches(command.targetId, DefaultAholoObservatoryTargetId) ||
                   Normalize(command.cardId).ToLowerInvariant().Contains("aholo") ||
                   Normalize(command.socketId).ToLowerInvariant().Contains("aholo");
        }

        private bool ApplyOverwatchFilter(HapaCommand command)
        {
            var telemetry = ResolveTargetTelemetry(command.targetId);
            if (telemetry == null)
            {
                Debug.LogWarning("HapaInputRouter could not apply Overwatch filter because no target telemetry surface was found.", this);
                return false;
            }

            var filterKind = ResolveFilterKind(command);
            var filterValue = ResolveFilterValue(command);
            var applied = telemetry.ApplyOverwatchFilter(filterKind, filterValue);
            if (!applied)
            {
                Debug.LogWarning($"HapaInputRouter could not apply Overwatch filter '{filterKind}' for '{telemetry.NodeId}'.", this);
            }

            nodeCardPanel?.Show(telemetry.ShipView);
            return applied;
        }

        private bool ClearOverwatchFilter(HapaCommand command)
        {
            var telemetry = ResolveTargetTelemetry(command.targetId);
            if (telemetry == null)
            {
                Debug.LogWarning("HapaInputRouter could not clear Overwatch filter because no target telemetry surface was found.", this);
                return false;
            }

            telemetry.ClearOverwatchFilter();
            nodeCardPanel?.Show(telemetry.ShipView);
            return true;
        }

        private bool RecordAuthorizedActionRequest(HapaCommand command)
        {
            SelectCommandTargetIfPresent(command.targetId);
            Debug.Log(
                $"HapaInputRouter recorded authorized-action request '{command.operationId}' with grant '{command.authorityGrantId}', confirmation '{command.confirmationState}', result '{command.authorityResult}'.",
                this);
            return true;
        }

        private HapaNodeControlTelemetry ResolveTargetTelemetry(string targetId)
        {
            var ship = FindShip(targetId) ?? ResolveCurrentShip();
            return ship == null ? null : ship.GetComponent<HapaNodeControlTelemetry>();
        }

        private static string ResolveFilterKind(HapaCommand command)
        {
            if (!string.IsNullOrWhiteSpace(command.filterKind))
            {
                return command.filterKind;
            }

            if (!string.IsNullOrWhiteSpace(command.cardId))
            {
                return command.cardId;
            }

            return command.socketId;
        }

        private static string ResolveFilterValue(HapaCommand command)
        {
            if (!string.IsNullOrWhiteSpace(command.filterValue))
            {
                return command.filterValue;
            }

            if (!string.IsNullOrWhiteSpace(command.socketId))
            {
                return command.socketId;
            }

            return command.cardId;
        }

        private NodeShipView FindShip(string targetId)
        {
            if (string.IsNullOrWhiteSpace(targetId))
            {
                return selectedShip;
            }

            for (var i = 0; i < ships.Count; i++)
            {
                var ship = ships[i];
                if (ship == null)
                {
                    continue;
                }

                if (Matches(targetId, ShipId(ship)) || Matches(targetId, ship.name) || Matches(targetId, ship.Node?.displayName))
                {
                    return ship;
                }
            }

            return null;
        }

        private void ApplyCommandDefaults(ref HapaCommand command)
        {
            if (command.type != HapaCommandType.PlaySafeDutyCard)
            {
                if (command.type != HapaCommandType.PlayNodeDutyCard)
                {
                    return;
                }

                var currentShip = ResolveCurrentShip();
                if (string.IsNullOrWhiteSpace(command.targetId))
                {
                    command.targetId = ShipId(currentShip);
                }

                if (string.IsNullOrWhiteSpace(command.cardId))
                {
                    command.cardId = ResolveDefaultNodeDutyCardId();
                }

                if (string.IsNullOrWhiteSpace(command.socketId))
                {
                    command.socketId = ResolveNodeDutySocketId(currentShip);
                }

                return;
            }

            if (string.IsNullOrWhiteSpace(command.targetId))
            {
                command.targetId = ResolveDefaultDutyTargetId();
            }

            if (string.IsNullOrWhiteSpace(command.cardId))
            {
                command.cardId = ResolveDefaultDutyCardId();
            }

            if (string.IsNullOrWhiteSpace(command.socketId))
            {
                command.socketId = ResolveDefaultDutySocketId();
            }
        }

        private NodeShipView ResolveCurrentShip()
        {
            if (selectedShip != null)
            {
                return selectedShip;
            }

            return selectionController != null ? selectionController.SelectedShip : null;
        }

        private string ResolveDefaultDutyTargetId()
        {
            return string.IsNullOrWhiteSpace(defaultDutyTargetId)
                ? DefaultTelemetryTargetId
                : defaultDutyTargetId;
        }

        private string ResolveDefaultDutyCardId()
        {
            return string.IsNullOrWhiteSpace(defaultDutyCardId)
                ? DefaultTelemetryCardId
                : defaultDutyCardId;
        }

        private string ResolveDefaultDutySocketId()
        {
            return string.IsNullOrWhiteSpace(defaultDutySocketId)
                ? DefaultTelemetrySocketId
                : defaultDutySocketId;
        }

        private string ResolveDefaultNodeDutyCardId()
        {
            return string.IsNullOrWhiteSpace(defaultNodeDutyCardId)
                ? DefaultNodeDutyCardId
                : defaultNodeDutyCardId;
        }

        private string ResolveNodeDutySocketId(NodeShipView ship)
        {
            if (ship?.Node?.duties != null && ship.Node.duties.Length > 0 && !string.IsNullOrWhiteSpace(ship.Node.duties[0]))
            {
                return "node-control-" + Normalize(ship.Node.duties[0]).ToLowerInvariant();
            }

            return string.IsNullOrWhiteSpace(defaultNodeDutySocketId)
                ? DefaultNodeDutySocketId
                : defaultNodeDutySocketId;
        }

        private void ResolveReferences()
        {
            if (raycastCamera == null)
            {
                raycastCamera = Camera.main;
            }

            selectionController ??= FindAnyObjectByType<ShipSelectionController>();
            repoStateHud ??= FindAnyObjectByType<RepoStateHud>();
            nodeCardPanel ??= FindAnyObjectByType<NodeCardPanel>();
            focusCamera ??= FindAnyObjectByType<ShipFocusCamera>();
            interiorNavigator ??= FindAnyObjectByType<HapaShipInteriorNavigator>();
        }

        public static string ShipId(NodeShipView ship)
        {
            return ship == null ? string.Empty : ship.Node?.id ?? ship.name;
        }

        public static bool TryParseCommand(string command, out HapaCommandType commandType)
        {
            commandType = HapaCommandType.SelectShip;
            if (string.IsNullOrWhiteSpace(command))
            {
                return false;
            }

            var normalized = command.Replace("-", string.Empty).Replace("_", string.Empty).Replace(" ", string.Empty);
            switch (normalized.ToLowerInvariant())
            {
                case "nextship":
                case "nextnode":
                case "nextlocation":
                    commandType = HapaCommandType.CycleShip;
                    return true;
                case "previousship":
                case "prevship":
                case "previousnode":
                case "prevnode":
                case "previouslocation":
                case "prevlocation":
                    commandType = HapaCommandType.CycleShip;
                    return true;
                case "openmap":
                case "routemap":
                case "openroutemap":
                    commandType = HapaCommandType.EnterInterior;
                    return true;
                case "focuspanel":
                case "centerpanel":
                    commandType = HapaCommandType.SetInteriorCameraPose;
                    return true;
                case "resetroute":
                case "resetrouting":
                    commandType = HapaCommandType.Recenter;
                    return true;
                case "focuslane":
                case "focusboardlane":
                case "selectlane":
                    commandType = HapaCommandType.ApplyOverwatchFilter;
                    return true;
                case "nextlane":
                case "previouslane":
                case "prevlane":
                case "cyclelane":
                case "nextcard":
                case "previouscard":
                case "prevcard":
                case "stepcard":
                case "cyclecard":
                case "selectedcardpreview":
                    commandType = HapaCommandType.CycleOverwatchFilter;
                    return true;
                case "readytasks":
                case "focusready":
                case "showready":
                case "opentasksready":
                case "blockedtasks":
                case "focusblocked":
                case "showblocked":
                case "blockerrack":
                case "nextuptasks":
                case "focusnextup":
                case "questnextup":
                    commandType = HapaCommandType.ApplyOverwatchFilter;
                    return true;
                case "loretimeline":
                case "timelinepanel":
                case "provenancewall":
                case "sourcewall":
                case "sourcereview":
                case "canonvault":
                case "inferencepanel":
                case "avataridentity":
                case "identitypanel":
                case "avataridentitypanel":
                case "avatarrigs":
                case "avatarrigreadiness":
                case "rigreadiness":
                case "avatarrigpanel":
                case "avatarcrew":
                case "avatarcrewstations":
                case "crewstations":
                case "crewpanel":
                case "avatarportrait":
                case "portraitassets":
                case "avatarportraitassets":
                case "avatarportraitpanel":
                case "aholosource":
                case "aholosourceasset":
                case "sourceasset":
                case "aholoviewer":
                case "aholoviewercontrols":
                case "viewercontrols":
                case "ahololod":
                case "ahololodstatus":
                case "lodstatus":
                case "aholopublication":
                case "aholopublicationgate":
                case "publicationgate":
                    commandType = HapaCommandType.ApplyOverwatchFilter;
                    return true;
                case "nexttask":
                case "previoustask":
                case "prevtask":
                case "cycletask":
                case "nextquesttask":
                case "previousquesttask":
                case "prevquesttask":
                case "cyclequesttask":
                case "nextlorepanel":
                case "previouslorepanel":
                case "prevlorepanel":
                case "cyclelorepanel":
                case "nextavatarpanel":
                case "previousavatarpanel":
                case "prevavatarpanel":
                case "cycleavatarpanel":
                case "nextaholopanel":
                case "previousaholopanel":
                case "prevaholopanel":
                case "cycleaholopanel":
                    commandType = HapaCommandType.CycleOverwatchFilter;
                    return true;
                case "clearboardfocus":
                case "clearboardfilter":
                case "cleartaskfocus":
                case "clearquesttask":
                case "clearquestfocus":
                case "clearlorefocus":
                case "clearavatarfocus":
                case "clearaholofocus":
                    commandType = HapaCommandType.ClearOverwatchFilter;
                    return true;
                case "returnroom":
                case "returntoroom":
                case "roomview":
                case "returntaskbay":
                case "taskbayroom":
                case "questroom":
                case "returnloreroom":
                case "loreroom":
                case "returnavatarroom":
                case "avatarroom":
                case "avatarfoundryroom":
                case "returnaholoroom":
                case "aholoroom":
                case "aholoobservatoryroom":
                    commandType = HapaCommandType.SetInteriorCameraPose;
                    return true;
            }

            foreach (HapaCommandType candidate in Enum.GetValues(typeof(HapaCommandType)))
            {
                if (string.Equals(normalized, candidate.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    commandType = candidate;
                    return true;
                }
            }

            return false;
        }

        private static int ResolveCycleDirection(string command)
        {
            var normalized = Normalize(command).ToLowerInvariant();
            return normalized.Contains("prev") || normalized.Contains("previous") ? -1 : 1;
        }

        private static void ApplyBoardNavigationDefaults(
            string rawCommand,
            HapaCommandType commandType,
            ref string targetId,
            ref string cardId,
            ref string socketId,
            ref string filterKind,
            ref string filterValue)
        {
            if (commandType != HapaCommandType.ApplyOverwatchFilter &&
                commandType != HapaCommandType.CycleOverwatchFilter &&
                commandType != HapaCommandType.ClearOverwatchFilter)
            {
                return;
            }

            var normalized = Normalize(rawCommand).ToLowerInvariant();
            var questTaskCommand = IsQuestTaskCommand(normalized);
            var loreBrowseCommand = IsLoreBrowseCommand(normalized);
            var avatarFoundryCommand = IsAvatarFoundryCommand(normalized);
            var aholoObservatoryCommand = IsAholoObservatoryCommand(normalized);
            if (string.IsNullOrWhiteSpace(targetId))
            {
                targetId = aholoObservatoryCommand
                    ? DefaultAholoObservatoryTargetId
                    : avatarFoundryCommand
                    ? DefaultAvatarFoundryTargetId
                    : loreBrowseCommand
                    ? DefaultLoreArchiveTargetId
                    : questTaskCommand ? DefaultQuestTaskTargetId : DefaultTelemetryTargetId;
            }

            if (string.IsNullOrWhiteSpace(cardId))
            {
                cardId = aholoObservatoryCommand
                    ? ResolveAholoObservatoryCardId(normalized)
                    : avatarFoundryCommand
                    ? ResolveAvatarFoundryCardId(normalized)
                    : loreBrowseCommand
                    ? ResolveLoreBrowseCardId(normalized)
                    : questTaskCommand
                    ? ResolveQuestTaskCardId(normalized)
                    : normalized.Contains("card") || normalized.Contains("task")
                    ? "board-selected-card"
                    : "board-lane-focus";
            }

            if (string.IsNullOrWhiteSpace(socketId))
            {
                socketId = aholoObservatoryCommand
                    ? DefaultAholoObservatorySocketId
                    : avatarFoundryCommand
                    ? DefaultAvatarFoundrySocketId
                    : loreBrowseCommand
                    ? DefaultLoreArchiveSocketId
                    : questTaskCommand ? DefaultQuestTaskSocketId : DefaultTelemetrySocketId;
            }

            if (commandType == HapaCommandType.ClearOverwatchFilter)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(filterKind))
            {
                filterKind = aholoObservatoryCommand
                    ? ResolveAholoObservatoryFilterKind(normalized)
                    : avatarFoundryCommand
                    ? ResolveAvatarFoundryFilterKind(normalized)
                    : loreBrowseCommand
                    ? ResolveLoreBrowseFilterKind(normalized)
                    : questTaskCommand
                    ? ResolveQuestTaskFilterKind(normalized)
                    : normalized.Contains("card") || normalized.Contains("task") ? "task" : "state";
            }

            if (commandType == HapaCommandType.ApplyOverwatchFilter && string.IsNullOrWhiteSpace(filterValue))
            {
                filterValue = aholoObservatoryCommand
                    ? ResolveAholoObservatoryFilterValue(normalized)
                    : avatarFoundryCommand
                    ? ResolveAvatarFoundryFilterValue(normalized)
                    : loreBrowseCommand
                    ? ResolveLoreBrowseFilterValue(normalized)
                    : questTaskCommand ? ResolveQuestTaskFilterValue(normalized) : "in_progress";
            }
        }

        private static bool IsQuestTaskCommand(string normalized)
        {
            return normalized.Contains("quest") ||
                   normalized.Contains("readytask") ||
                   normalized.Contains("blockedtask") ||
                   normalized.Contains("blockerrack") ||
                   normalized.Contains("nextuptask") ||
                   normalized.Contains("opentasks") ||
                   normalized.Contains("taskfocus") ||
                   normalized.Contains("cleartask") ||
                   normalized.Contains("nexttask") ||
                   normalized.Contains("previoustask") ||
                   normalized.Contains("prevtask") ||
                   normalized.Contains("cycletask");
        }

        private static string ResolveQuestTaskCardId(string normalized)
        {
            if (normalized.Contains("blocked") || normalized.Contains("blocker"))
            {
                return "quest-blocker-rack";
            }

            if (normalized.Contains("next") || normalized.Contains("prev") || normalized.Contains("cycle"))
            {
                return "quest-selected-task";
            }

            return "quest-ready-tasks";
        }

        private static string ResolveQuestTaskFilterKind(string normalized)
        {
            return normalized.Contains("next") || normalized.Contains("prev") || normalized.Contains("cycle")
                ? "task"
                : "state";
        }

        private static string ResolveQuestTaskFilterValue(string normalized)
        {
            if (normalized.Contains("blocked") || normalized.Contains("blocker"))
            {
                return "blocked";
            }

            if (normalized.Contains("nextup"))
            {
                return "in_progress";
            }

            return "backlog";
        }

        private static bool IsLoreBrowseCommand(string normalized)
        {
            return normalized.Contains("lore") ||
                   normalized.Contains("timelinepanel") ||
                   normalized.Contains("provenancewall") ||
                   normalized.Contains("sourcewall") ||
                   normalized.Contains("sourcereview") ||
                   normalized.Contains("canonvault") ||
                   normalized.Contains("inferencepanel");
        }

        private static string ResolveLoreBrowseCardId(string normalized)
        {
            if (normalized.Contains("provenance"))
            {
                return "lore-provenance-panel";
            }

            if (normalized.Contains("source"))
            {
                return "lore-source-review-panel";
            }

            if (normalized.Contains("canon"))
            {
                return "lore-canon-vault-panel";
            }

            if (normalized.Contains("inference"))
            {
                return "lore-inference-panel";
            }

            if (normalized.Contains("next") || normalized.Contains("prev") || normalized.Contains("cycle"))
            {
                return "lore-selected-panel";
            }

            if (normalized.Contains("clear"))
            {
                return "lore-reading-room";
            }

            return "lore-timeline-panel";
        }

        private static string ResolveLoreBrowseFilterKind(string normalized)
        {
            return "task";
        }

        private static string ResolveLoreBrowseFilterValue(string normalized)
        {
            return DefaultLoreArchiveTaskId;
        }

        private static bool IsAvatarFoundryCommand(string normalized)
        {
            return normalized.Contains("avatar") ||
                   normalized.Contains("identitypanel") ||
                   normalized.Contains("rigreadiness") ||
                   normalized.Contains("crewstations") ||
                   normalized.Contains("crewpanel") ||
                   normalized.Contains("portraitassets") ||
                   normalized.Contains("portraitpanel");
        }

        private static string ResolveAvatarFoundryCardId(string normalized)
        {
            if (normalized.Contains("rig"))
            {
                return "avatar-rig-readiness";
            }

            if (normalized.Contains("crew"))
            {
                return "avatar-crew-stations";
            }

            if (normalized.Contains("portrait") || normalized.Contains("asset"))
            {
                return "avatar-portrait-assets";
            }

            if (normalized.Contains("next") || normalized.Contains("prev") || normalized.Contains("cycle"))
            {
                return "avatar-selected-panel";
            }

            if (normalized.Contains("clear") || normalized.Contains("room"))
            {
                return "avatar-foundry-room";
            }

            return "avatar-identity-status";
        }

        private static string ResolveAvatarFoundryFilterKind(string normalized)
        {
            return "task";
        }

        private static string ResolveAvatarFoundryFilterValue(string normalized)
        {
            return DefaultAvatarFoundryTaskId;
        }

        private static bool IsAholoObservatoryCommand(string normalized)
        {
            return normalized.Contains("aholo") ||
                   normalized.Contains("sourceasset") ||
                   normalized.Contains("viewercontrols") ||
                   normalized.Contains("lodstatus") ||
                   normalized.Contains("publicationgate");
        }

        private static string ResolveAholoObservatoryCardId(string normalized)
        {
            if (normalized.Contains("viewer"))
            {
                return "aholo-viewer-controls";
            }

            if (normalized.Contains("lod"))
            {
                return "aholo-lod-status";
            }

            if (normalized.Contains("publication") || normalized.Contains("publish"))
            {
                return "aholo-publication-gate";
            }

            if (normalized.Contains("next") || normalized.Contains("prev") || normalized.Contains("cycle"))
            {
                return "aholo-selected-panel";
            }

            if (normalized.Contains("clear") || normalized.Contains("room"))
            {
                return "aholo-observatory-room";
            }

            return "aholo-source-asset";
        }

        private static string ResolveAholoObservatoryFilterKind(string normalized)
        {
            return "task";
        }

        private static string ResolveAholoObservatoryFilterValue(string normalized)
        {
            return DefaultAholoObservatoryTaskId;
        }

        private static bool WasPressed(Keyboard keyboard, Key key)
        {
            var control = keyboard[key];
            return control != null && control.wasPressedThisFrame;
        }

        private static bool Matches(string left, string right)
        {
            return string.Equals(Normalize(left), Normalize(right), StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Replace("-", string.Empty).Replace("_", string.Empty).Replace(" ", string.Empty).Trim();
        }

        private static int Mod(int value, int modulo)
        {
            return (value % modulo + modulo) % modulo;
        }

        private bool HasProcessedBridgeCommand(string commandId)
        {
            return !string.IsNullOrWhiteSpace(commandId) && processedBridgeCommandIds.Contains(commandId);
        }

        private void RememberProcessedBridgeCommand(string commandId)
        {
            if (string.IsNullOrWhiteSpace(commandId) || !processedBridgeCommandIds.Add(commandId))
            {
                return;
            }

            processedBridgeCommandIdOrder.Enqueue(commandId);
            while (processedBridgeCommandIdOrder.Count > MaxProcessedBridgeCommandIds)
            {
                processedBridgeCommandIds.Remove(processedBridgeCommandIdOrder.Dequeue());
            }
        }
    }
}
