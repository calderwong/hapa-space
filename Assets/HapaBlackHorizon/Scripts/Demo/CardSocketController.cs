using System;
using HapaBlackHorizon.Interaction;
using HapaBlackHorizon.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace HapaBlackHorizon.Demo
{
    [Serializable]
    public struct CardSocketCommand
    {
        public string targetId;
        public string cardId;
        public string socketId;
        public string provenance;
        public NodeShipView targetShip;
    }

    [Serializable]
    public sealed class CardSocketEvent : UnityEvent<CardSocketCommand>
    {
    }

    [DisallowMultipleComponent]
    public sealed class CardSocketController : MonoBehaviour
    {
        [SerializeField] private string acceptedCardId = "telemetry-patrol";
        [SerializeField] private string socketId = "telemetry-sensor-console";
        [SerializeField] private string preferredTargetId = "hapa-telemetry-node";
        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private Renderer[] glowRenderers = Array.Empty<Renderer>();
        [SerializeField] private Light[] glowLights = Array.Empty<Light>();
        [SerializeField] private Color idleColor = new Color(0.08f, 0.28f, 0.34f);
        [SerializeField] private Color acceptedColor = new Color(0.18f, 1f, 0.68f);
        [SerializeField] private CardSocketEvent onSafeCardAccepted = new CardSocketEvent();

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private MaterialPropertyBlock propertyBlock;

        public event Action<CardSocketCommand> SafeCardAccepted;

        public string SocketId => socketId;
        public string AcceptedCardId => acceptedCardId;
        public string PreferredTargetId => preferredTargetId;
        public CardSocketEvent OnSafeCardAccepted => onSafeCardAccepted;

        private void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
        }

        private void OnEnable()
        {
            if (inputRouter != null)
            {
                inputRouter.CommandIssued += HandleRouterCommand;
            }

            ApplyGlow(idleColor, false);
        }

        private void OnDisable()
        {
            if (inputRouter != null)
            {
                inputRouter.CommandIssued -= HandleRouterCommand;
            }
        }

        public void HandleCommand(HapaCommand command)
        {
            HandleRouterCommand(command);
        }

        private void HandleRouterCommand(HapaCommand command)
        {
            if (command.type != HapaCommandType.PlaySafeDutyCard)
            {
                return;
            }

            if (!Matches(command.cardId, acceptedCardId) || !MatchesOrEmpty(command.socketId, socketId))
            {
                return;
            }

            var targetShip = ResolveTargetShip(command.targetId);
            if (!AcceptsTarget(command.targetId, targetShip))
            {
                return;
            }

            var socketCommand = new CardSocketCommand
            {
                targetId = string.IsNullOrWhiteSpace(command.targetId) ? preferredTargetId : command.targetId,
                cardId = command.cardId,
                socketId = socketId,
                provenance = command.provenance,
                targetShip = targetShip
            };

            ApplyGlow(acceptedColor, true);
            Debug.Log(
                $"CardSocketController accepted '{acceptedCardId}' for '{socketCommand.targetId}'. Visual-only duty card; no live telemetry or service health checked.",
                this);
            SafeCardAccepted?.Invoke(socketCommand);
            onSafeCardAccepted.Invoke(socketCommand);
        }

        private NodeShipView ResolveTargetShip(string targetId)
        {
            var ships = FindObjectsByType<NodeShipView>(FindObjectsInactive.Exclude);

            if (!string.IsNullOrWhiteSpace(preferredTargetId))
            {
                var preferredShip = FindPreferredShip(ships);
                if (string.IsNullOrWhiteSpace(targetId) || Matches(targetId, preferredTargetId) || MatchesShip(targetId, preferredShip))
                {
                    return preferredShip;
                }

                return null;
            }

            for (var i = 0; i < ships.Length; i++)
            {
                var ship = ships[i];
                if (ship == null)
                {
                    continue;
                }

                if (Matches(targetId, ship.Node?.id) || Matches(targetId, ship.Node?.displayName) || Matches(targetId, ship.name))
                {
                    return ship;
                }
            }

            return null;
        }

        private NodeShipView FindPreferredShip(NodeShipView[] ships)
        {
            for (var i = 0; i < ships.Length; i++)
            {
                if (Matches(ships[i]?.Node?.id, preferredTargetId))
                {
                    return ships[i];
                }

                if (Matches(ships[i]?.Node?.displayName, preferredTargetId) || Matches(ships[i]?.name, preferredTargetId))
                {
                    return ships[i];
                }
            }

            return null;
        }

        private bool AcceptsTarget(string targetId, NodeShipView targetShip)
        {
            if (string.IsNullOrWhiteSpace(preferredTargetId))
            {
                return string.IsNullOrWhiteSpace(targetId) || targetShip != null;
            }

            return string.IsNullOrWhiteSpace(targetId) || Matches(targetId, preferredTargetId) || MatchesShip(targetId, targetShip);
        }

        private static bool MatchesShip(string targetId, NodeShipView ship)
        {
            return ship != null
                && (Matches(targetId, ship.Node?.id) || Matches(targetId, ship.Node?.displayName) || Matches(targetId, ship.name));
        }

        private void ApplyGlow(Color color, bool lightsEnabled)
        {
            for (var i = 0; i < glowRenderers.Length; i++)
            {
                var glowRenderer = glowRenderers[i];
                if (glowRenderer == null)
                {
                    continue;
                }

                glowRenderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor(BaseColorId, color);
                propertyBlock.SetColor(ColorId, color);
                glowRenderer.SetPropertyBlock(propertyBlock);
            }

            for (var i = 0; i < glowLights.Length; i++)
            {
                var glowLight = glowLights[i];
                if (glowLight == null)
                {
                    continue;
                }

                glowLight.enabled = lightsEnabled;
                glowLight.color = color;
            }
        }

        private static bool MatchesOrEmpty(string left, string right)
        {
            return string.IsNullOrWhiteSpace(left) || Matches(left, right);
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
    }
}
