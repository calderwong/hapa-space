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
            string sessionCode = "")
        {
            return new HapaCommand
            {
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
        private const string DefaultTelemetryTargetId = "hapa-telemetry-node";
        private const string DefaultTelemetryCardId = "telemetry-patrol";
        private const string DefaultTelemetrySocketId = "telemetry-sensor-console";
        private const string DefaultNodeDutyCardId = "node-duty-pulse";
        private const string DefaultNodeDutySocketId = "node-control-duty";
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
            string sessionCode = "")
        {
            if (!TryParseCommand(command, out var commandType))
            {
                Debug.LogWarning($"HapaInputRouter rejected unknown bridge command '{command}'.", this);
                return false;
            }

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
                sessionCode));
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

            return envelope != null && SubmitBridgeCommand(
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
                envelope.sessionCode);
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
            if (!applied)
            {
                Debug.LogWarning($"HapaInputRouter could not cycle Overwatch filter '{filterKind}' for '{telemetry.NodeId}'.", this);
            }

            nodeCardPanel?.Show(telemetry.ShipView);
            return applied;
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
    }
}
