using System.Collections;
using HapaBlackHorizon.Interaction;
using HapaBlackHorizon.Runtime;
using UnityEngine;

namespace HapaBlackHorizon.Demo
{
    [DisallowMultipleComponent]
    public sealed class TelemetryPatrolDemo : MonoBehaviour
    {
        private const string DefaultTelemetryNodeId = "hapa-telemetry-node";
        private const string DefaultTelemetryCardId = "telemetry-patrol";
        private const string DefaultTelemetrySocketId = "telemetry-sensor-console";
        private const string VisualOnlyStatus = "Telemetry Patrol\nvisual-only\nNo live service health checked";

        [Header("Semantic Target")]
        [SerializeField] private string telemetryNodeId = DefaultTelemetryNodeId;
        [SerializeField] private string telemetryCardId = DefaultTelemetryCardId;
        [SerializeField] private string telemetrySocketId = DefaultTelemetrySocketId;

        [Header("Runtime Wiring")]
        [SerializeField] private CardSocketController cardSocket;
        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private HapaShipInteriorNavigator interiorNavigator;
        [SerializeField] private Transform sweepOrigin;

        [Header("Visual Proof")]
        [SerializeField] private LineRenderer sweepLine;
        [SerializeField] private LineRenderer sweepRing;
        [SerializeField] private TextMesh statusLabel;
        [SerializeField] private Light sweepLight;
        [SerializeField] private float sweepRadius = 28f;
        [SerializeField] private float verticalOffset = 2.25f;
        [SerializeField] private float durationSeconds = 4f;
        [SerializeField] private int ringSegments = 96;
        [SerializeField] private bool runFallbackWhenTargetMissing = true;
        [SerializeField] private bool suppressVisualsInsideInterior = true;
        [SerializeField] private Color sweepColor = new Color(0.18f, 1f, 0.85f, 1f);
        [SerializeField] private Color standbyColor = new Color(0.62f, 0.82f, 1f, 0.95f);
        [SerializeField] private Color missingTargetColor = new Color(1f, 0.68f, 0.24f, 1f);
        [SerializeField] private bool runtimeDefaultsMigrated;

        private Coroutine activeSweep;
        private bool subscribedDirectlyToRouter;

        private void Awake()
        {
            ApplyRuntimeDefaults();
            ResolveReferences();
            sweepOrigin ??= transform;
            EnsureVisuals();
            SetStatus("Telemetry Patrol\nvisual-only standby\nNo live service health checked", standbyColor, GetSweepCenter(null));
        }

        private void OnEnable()
        {
            ApplyRuntimeDefaults();
            ResolveReferences();
            if (cardSocket != null)
            {
                cardSocket.SafeCardAccepted += HandleSafeCardAccepted;
            }
            else if (inputRouter != null)
            {
                inputRouter.CommandIssued += HandleRouterCommand;
                subscribedDirectlyToRouter = true;
            }

            EnsureVisuals();
            ApplyStatusLabelVisibility();
        }

        private void OnDisable()
        {
            if (cardSocket != null)
            {
                cardSocket.SafeCardAccepted -= HandleSafeCardAccepted;
            }

            if (inputRouter != null && subscribedDirectlyToRouter)
            {
                inputRouter.CommandIssued -= HandleRouterCommand;
            }

            subscribedDirectlyToRouter = false;
        }

        private void LateUpdate()
        {
            if (ApplyInteriorSuppression())
            {
                return;
            }

            if (statusLabel == null)
            {
                return;
            }

            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            statusLabel.transform.rotation = Quaternion.LookRotation(
                statusLabel.transform.position - mainCamera.transform.position,
                mainCamera.transform.up);
        }

        public void PlayTelemetryPatrol()
        {
            BeginPatrol(null, telemetryNodeId, "Manual component trigger. Safe visual proof only.", "Manual");
        }

        public void PlayForTelemetryNode()
        {
            PlayTelemetryPatrol();
        }

        private void HandleSafeCardAccepted(CardSocketCommand command)
        {
            if (!Matches(command.cardId, telemetryCardId) || !MatchesOrEmpty(command.socketId, telemetrySocketId))
            {
                return;
            }

            BeginPatrol(command.targetShip, command.targetId, command.provenance, "CardSocketController");
        }

        private void HandleRouterCommand(HapaCommand command)
        {
            if (command.type != HapaCommandType.PlaySafeDutyCard)
            {
                return;
            }

            if (!Matches(command.cardId, telemetryCardId) || !MatchesOrEmpty(command.socketId, telemetrySocketId))
            {
                return;
            }

            BeginPatrol(null, command.targetId, command.provenance, "HapaInputRouter direct fallback");
        }

        private void BeginPatrol(NodeShipView requestedShip, string requestedTargetId, string provenance, string triggerSource)
        {
            var targetShip = ResolveTelemetryTarget(requestedShip);
            if (targetShip == null && !runFallbackWhenTargetMissing)
            {
                SetStatus("Telemetry Patrol\ntelemetry node not wired\nNo live health checked", missingTargetColor, GetSweepCenter(null));
                Debug.LogWarning(
                    $"Telemetry Patrol could not find '{telemetryNodeId}'. No live repo/service health was checked. Trigger source: {triggerSource}.",
                    this);
                return;
            }

            if (activeSweep != null)
            {
                StopCoroutine(activeSweep);
            }

            activeSweep = StartCoroutine(RunSweep(targetShip, requestedTargetId, provenance, triggerSource));
        }

        private IEnumerator RunSweep(NodeShipView targetShip, string requestedTargetId, string provenance, string triggerSource)
        {
            EnsureVisuals();
            if (sweepLine == null || sweepRing == null)
            {
                yield break;
            }

            sweepLine.enabled = true;
            sweepRing.enabled = true;
            if (sweepLight != null)
            {
                sweepLight.enabled = true;
            }

            var elapsed = 0f;
            var targetLabel = targetShip != null
                ? ShipLabel(targetShip)
                : string.IsNullOrWhiteSpace(requestedTargetId) ? telemetryNodeId : requestedTargetId;

            if (targetShip == null)
            {
                Debug.LogWarning(
                    $"Telemetry Patrol visual sweep is using fallback origin because '{telemetryNodeId}' is not present in the active scene. Visual-only; no live repo/service health checked.",
                    this);
            }

            Debug.Log(
                $"Telemetry Patrol visual-only sweep started for '{targetLabel}' via {triggerSource}. No live repo/service health checked. Provenance: {provenance}",
                this);

            while (elapsed < durationSeconds)
            {
                elapsed += Time.deltaTime;
                var progress = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, durationSeconds));
                var origin = GetSweepCenter(targetShip);
                var radius = ResolveSweepRadius(targetShip);
                var angle = progress * Mathf.PI * 2f;
                var end = origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

                sweepLine.SetPosition(0, origin);
                sweepLine.SetPosition(1, end);
                DrawRing(origin, radius);
                PositionStatusLabel(origin);

                if (sweepLight != null)
                {
                    sweepLight.transform.position = origin;
                    sweepLight.range = Mathf.Max(8f, radius * 0.55f);
                    sweepLight.intensity = Mathf.Lerp(0.65f, 2.15f, Mathf.Sin(progress * Mathf.PI));
                }

                SetStatus(VisualOnlyStatus, targetShip == null ? missingTargetColor : sweepColor, origin);
                yield return null;
            }

            sweepLine.enabled = false;
            sweepRing.enabled = false;
            if (sweepLight != null)
            {
                sweepLight.enabled = false;
            }

            SetStatus("Telemetry Patrol\nvisual-only complete\nNo live health checked", standbyColor, GetSweepCenter(targetShip));
            Debug.Log(
                $"Telemetry Patrol visual sweep complete for '{targetLabel}'. This demo did not check live runtime, repository, or service health.",
                this);
            activeSweep = null;
        }

        private void ResolveReferences()
        {
            cardSocket ??= GetComponentInChildren<CardSocketController>(true);
            cardSocket ??= FindAnyObjectByType<CardSocketController>();
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
            interiorNavigator ??= FindAnyObjectByType<HapaShipInteriorNavigator>();
        }

        private void ApplyRuntimeDefaults()
        {
            if (string.IsNullOrWhiteSpace(telemetryNodeId))
            {
                telemetryNodeId = DefaultTelemetryNodeId;
            }

            if (string.IsNullOrWhiteSpace(telemetryCardId))
            {
                telemetryCardId = DefaultTelemetryCardId;
            }

            if (string.IsNullOrWhiteSpace(telemetrySocketId))
            {
                telemetrySocketId = DefaultTelemetrySocketId;
            }

            if (sweepRadius <= 0f)
            {
                sweepRadius = 28f;
            }

            if (verticalOffset <= 0f)
            {
                verticalOffset = 2.25f;
            }

            if (durationSeconds <= 0f)
            {
                durationSeconds = 4f;
            }

            if (ringSegments < 24)
            {
                ringSegments = 96;
            }

            if (sweepColor.a <= 0f)
            {
                sweepColor = new Color(0.18f, 1f, 0.85f, 1f);
            }

            if (standbyColor.a <= 0f)
            {
                standbyColor = new Color(0.62f, 0.82f, 1f, 0.95f);
            }

            if (missingTargetColor.a <= 0f)
            {
                missingTargetColor = new Color(1f, 0.68f, 0.24f, 1f);
            }

            if (!runtimeDefaultsMigrated)
            {
                runFallbackWhenTargetMissing = true;
                runtimeDefaultsMigrated = true;
            }
        }

        private NodeShipView ResolveTelemetryTarget(NodeShipView requestedShip)
        {
            if (string.IsNullOrWhiteSpace(telemetryNodeId) && requestedShip != null)
            {
                return requestedShip;
            }

            if (MatchesShip(requestedShip, telemetryNodeId))
            {
                return requestedShip;
            }

            return FindTelemetryShip();
        }

        private NodeShipView FindTelemetryShip()
        {
            var ships = FindObjectsByType<NodeShipView>(FindObjectsInactive.Exclude);
            for (var i = 0; i < ships.Length; i++)
            {
                if (MatchesShip(ships[i], telemetryNodeId))
                {
                    return ships[i];
                }
            }

            return null;
        }

        private Vector3 GetSweepCenter(NodeShipView targetShip)
        {
            var basePosition = targetShip != null
                ? targetShip.transform.position
                : sweepOrigin != null ? sweepOrigin.position : transform.position;

            return basePosition + Vector3.up * verticalOffset;
        }

        private float ResolveSweepRadius(NodeShipView targetShip)
        {
            var radius = Mathf.Max(3f, sweepRadius);
            var targetCollider = targetShip == null ? null : targetShip.GetComponentInChildren<Collider>();
            if (targetCollider != null)
            {
                radius = Mathf.Max(radius, targetCollider.bounds.extents.magnitude + 5f);
            }

            return radius;
        }

        private void DrawRing(Vector3 origin, float radius)
        {
            if (sweepRing == null)
            {
                return;
            }

            var segmentCount = Mathf.Clamp(ringSegments, 24, 192);
            sweepRing.positionCount = segmentCount;
            sweepRing.loop = true;
            for (var i = 0; i < segmentCount; i++)
            {
                var angle = (Mathf.PI * 2f * i) / segmentCount;
                sweepRing.SetPosition(i, origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius);
            }
        }

        private void EnsureVisuals()
        {
            if (sweepLine == null)
            {
                sweepLine = CreateLine("Telemetry Patrol Sweep Beam");
            }

            if (sweepRing == null)
            {
                sweepRing = CreateLine("Telemetry Patrol Sweep Ring");
            }

            ConfigureLine(sweepLine, 0.13f, 0.02f, false);
            ConfigureLine(sweepRing, 0.055f, 0.055f, true);

            if (statusLabel == null)
            {
                var labelObject = new GameObject("Telemetry Patrol Status Label");
                labelObject.transform.SetParent(transform, false);
                statusLabel = labelObject.AddComponent<TextMesh>();
            }

            statusLabel.anchor = TextAnchor.MiddleCenter;
            statusLabel.alignment = TextAlignment.Center;
            statusLabel.fontSize = 42;
            statusLabel.characterSize = 0.075f;

            if (sweepLight == null)
            {
                var lightObject = new GameObject("Telemetry Patrol Sweep Light");
                lightObject.transform.SetParent(transform, false);
                sweepLight = lightObject.AddComponent<Light>();
                sweepLight.type = LightType.Point;
            }

            sweepLight.color = sweepColor;
            sweepLight.enabled = false;
        }

        private LineRenderer CreateLine(string objectName)
        {
            var lineObject = new GameObject(objectName);
            lineObject.transform.SetParent(transform, false);
            return lineObject.AddComponent<LineRenderer>();
        }

        private void ConfigureLine(LineRenderer line, float startWidth, float endWidth, bool loop)
        {
            if (line == null)
            {
                return;
            }

            line.useWorldSpace = true;
            line.loop = loop;
            line.positionCount = loop ? Mathf.Clamp(ringSegments, 24, 192) : 2;
            line.startWidth = startWidth;
            line.endWidth = endWidth;
            line.startColor = sweepColor;
            line.endColor = loop ? sweepColor : new Color(sweepColor.r, sweepColor.g, sweepColor.b, 0f);
            line.enabled = false;

            if (line.sharedMaterial != null)
            {
                return;
            }

            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            if (shader == null)
            {
                return;
            }

            var material = new Material(shader)
            {
                name = "BH Runtime Telemetry Patrol Line"
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", sweepColor);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", sweepColor);
            }

            line.sharedMaterial = material;
        }

        private void SetStatus(string text, Color color, Vector3 origin)
        {
            if (statusLabel == null)
            {
                return;
            }

            statusLabel.text = text;
            statusLabel.color = color;
            PositionStatusLabel(origin);
            ApplyStatusLabelVisibility();
        }

        private void PositionStatusLabel(Vector3 origin)
        {
            if (statusLabel == null)
            {
                return;
            }

            statusLabel.transform.position = origin + Vector3.up * 2.2f;
        }

        private static string ShipLabel(NodeShipView ship)
        {
            return ship == null
                ? string.Empty
                : ship.Node?.id ?? ship.Node?.displayName ?? ship.name;
        }

        private static bool MatchesShip(NodeShipView ship, string targetId)
        {
            return ship != null
                && (Matches(targetId, ship.Node?.id) || Matches(targetId, ship.Node?.displayName) || Matches(targetId, ship.name));
        }

        private static bool MatchesOrEmpty(string left, string right)
        {
            return string.IsNullOrWhiteSpace(left) || Matches(left, right);
        }

        private static bool Matches(string left, string right)
        {
            return string.Equals(Normalize(left), Normalize(right), System.StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Replace("-", string.Empty).Replace("_", string.Empty).Replace(" ", string.Empty).Trim();
        }

        private bool ApplyInteriorSuppression()
        {
            if (!ShouldSuppressForInterior())
            {
                ApplyStatusLabelVisibility();

                return false;
            }

            if (statusLabel != null)
            {
                statusLabel.gameObject.SetActive(false);
            }

            if (sweepLine != null)
            {
                sweepLine.enabled = false;
            }

            if (sweepRing != null)
            {
                sweepRing.enabled = false;
            }

            if (sweepLight != null)
            {
                sweepLight.enabled = false;
            }

            return true;
        }

        private void ApplyStatusLabelVisibility()
        {
            if (statusLabel == null)
            {
                return;
            }

            statusLabel.gameObject.SetActive(!ShouldSuppressForInterior() && !ShouldHideStandbyStatus());
        }

        private bool ShouldHideStandbyStatus()
        {
            return activeSweep == null && FindTelemetryShip() == null;
        }

        private bool ShouldSuppressForInterior()
        {
            if (!suppressVisualsInsideInterior)
            {
                return false;
            }

            ResolveReferences();
            return interiorNavigator != null && interiorNavigator.IsInsideInterior;
        }
    }
}
