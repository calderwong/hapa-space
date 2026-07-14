using HapaBlackHorizon.Runtime;
using UnityEngine;

namespace HapaBlackHorizon.Interaction
{
    [DisallowMultipleComponent]
    public sealed class ShipFocusCamera : MonoBehaviour
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private float focusDistance = 18f;
        [SerializeField] private float focusHeight = 7f;
        [SerializeField] private float minimumDistance = 8f;
        [SerializeField] private float positionSmoothTime = 0.18f;
        [SerializeField] private float rotationLerpSpeed = 10f;
        [SerializeField] private float rendererOutlierAxisLimit = 90f;

        private NodeShipView targetShip;
        private Vector3 positionVelocity;
        private bool snapNextFrame;
        private bool focusLabelSuppressionActive;

        private void Awake()
        {
            controlledCamera ??= Camera.main;
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
        }

        private void OnEnable()
        {
            if (inputRouter != null)
            {
                inputRouter.CommandIssued += HandleCommand;
            }
        }

        private void OnDisable()
        {
            if (inputRouter != null)
            {
                inputRouter.CommandIssued -= HandleCommand;
            }
        }

        private void LateUpdate()
        {
            if (controlledCamera == null || targetShip == null)
            {
                return;
            }

            var bounds = BuildBounds(targetShip.transform, rendererOutlierAxisLimit);
            var targetPoint = targetShip.FocusAnchor == null ? bounds.center : targetShip.FocusAnchor.position;
            var radius = Mathf.Clamp(bounds.extents.magnitude, 1.5f, 6f);
            var distance = ResolveFocusDistance(targetShip, radius);
            var direction = -targetShip.transform.forward;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.01f)
            {
                direction = controlledCamera.transform.position - targetPoint;
                direction.y = 0f;
            }

            direction.Normalize();

            var desiredPosition = targetPoint + direction * distance + Vector3.up * ResolveFocusHeight(targetShip);
            var lookTarget = targetPoint;
            var desiredRotation = Quaternion.LookRotation(lookTarget - desiredPosition, Vector3.up);

            if (snapNextFrame)
            {
                controlledCamera.transform.SetPositionAndRotation(desiredPosition, desiredRotation);
                positionVelocity = Vector3.zero;
                snapNextFrame = false;
                Debug.Log($"[Hapa Black Horizon] Focus camera snapped to {targetShip.Node?.id ?? targetShip.name} at distance {distance:0.0} (raw bounds radius {bounds.extents.magnitude:0.0}).", this);
                return;
            }

            controlledCamera.transform.position = Vector3.SmoothDamp(
                controlledCamera.transform.position,
                desiredPosition,
                ref positionVelocity,
                positionSmoothTime);
            controlledCamera.transform.rotation = Quaternion.Slerp(
                controlledCamera.transform.rotation,
                desiredRotation,
                1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime));
        }

        public void Focus(NodeShipView ship)
        {
            if (ship == null)
            {
                return;
            }

            SetFocusLabelSuppression(null, false);
            targetShip = ship;
            SetFocusLabelSuppression(targetShip, true);
            snapNextFrame = true;
        }

        public void Clear()
        {
            SetFocusLabelSuppression(null, false);
            targetShip = null;
            positionVelocity = Vector3.zero;
        }

        private void SetFocusLabelSuppression(NodeShipView ship, bool suppressed)
        {
            if (focusLabelSuppressionActive)
            {
                SetAllWorldLabelsSuppressed(false);
                focusLabelSuppressionActive = false;
            }

            if (!suppressed || ship == null)
            {
                return;
            }

            SetAllWorldLabelsSuppressed(true);
            ship.SetWorldLabelsSuppressed(true);
            focusLabelSuppressionActive = true;
        }

        private static void SetAllWorldLabelsSuppressed(bool suppressed)
        {
            var ships = FindObjectsByType<NodeShipView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < ships.Length; i++)
            {
                if (ships[i] != null)
                {
                    ships[i].SetWorldLabelsSuppressed(suppressed);
                }
            }
        }

        private void HandleCommand(HapaCommand command)
        {
            if (command.type == HapaCommandType.Cancel)
            {
                Clear();
            }
        }

        private float ResolveFocusHeight(NodeShipView ship)
        {
            var nodeId = ship?.Node?.id ?? string.Empty;
            if (nodeId.Equals("hapa-spaceship-desktop-hijack", System.StringComparison.OrdinalIgnoreCase) ||
                nodeId.IndexOf("janus", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return 4.65f;
            }

            if (nodeId.Equals("hapa-overwatch-kanban", System.StringComparison.OrdinalIgnoreCase) ||
                nodeId.IndexOf("overwatch", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return 5.15f;
            }

            if (nodeId.Equals("hapa-open-tasks-node", System.StringComparison.OrdinalIgnoreCase) ||
                nodeId.IndexOf("open-tasks", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return 4.85f;
            }

            if (nodeId.Equals("hapa-lore-node", System.StringComparison.OrdinalIgnoreCase) ||
                nodeId.IndexOf("lore", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return 5.25f;
            }

            return Mathf.Clamp(focusHeight, 4f, 8f);
        }

        private float ResolveFocusDistance(NodeShipView ship, float radius)
        {
            var nodeId = ship?.Node?.id ?? string.Empty;
            if (nodeId.Equals("hapa-overwatch-kanban", System.StringComparison.OrdinalIgnoreCase) ||
                nodeId.IndexOf("overwatch", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return Mathf.Clamp(10.8f + radius * 0.45f, minimumDistance, 15.2f);
            }

            if (nodeId.Equals("hapa-open-tasks-node", System.StringComparison.OrdinalIgnoreCase) ||
                nodeId.IndexOf("open-tasks", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return Mathf.Clamp(11.2f + radius * 0.42f, minimumDistance, 15.6f);
            }

            if (nodeId.Equals("hapa-lore-node", System.StringComparison.OrdinalIgnoreCase) ||
                nodeId.IndexOf("lore", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return Mathf.Clamp(11.8f + radius * 0.48f, minimumDistance, 16.8f);
            }

            return Mathf.Clamp(focusDistance + radius, minimumDistance, 22f);
        }

        private static Bounds BuildBounds(Transform root, float rendererOutlierAxisLimit)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            var foundRenderer = false;
            var bounds = new Bounds(root.position, Vector3.one);
            var foundFallbackRenderer = false;
            var fallbackBounds = new Bounds(root.position, Vector3.one);
            if (renderers.Length > 0)
            {
                for (var i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] == null ||
                        !renderers[i].enabled ||
                        !renderers[i].gameObject.activeInHierarchy ||
                        renderers[i].GetComponent<TextMesh>() != null)
                    {
                        continue;
                    }

                    var rendererBounds = renderers[i].bounds;
                    if (!foundFallbackRenderer)
                    {
                        fallbackBounds = rendererBounds;
                        foundFallbackRenderer = true;
                    }
                    else
                    {
                        fallbackBounds.Encapsulate(rendererBounds);
                    }

                    var largestAxis = Mathf.Max(rendererBounds.size.x, Mathf.Max(rendererBounds.size.y, rendererBounds.size.z));
                    if (largestAxis > Mathf.Max(10f, rendererOutlierAxisLimit))
                    {
                        continue;
                    }

                    if (!foundRenderer)
                    {
                        bounds = rendererBounds;
                        foundRenderer = true;
                        continue;
                    }

                    bounds.Encapsulate(rendererBounds);
                }

                if (foundRenderer)
                {
                    return bounds;
                }

                if (foundFallbackRenderer)
                {
                    return fallbackBounds;
                }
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
    }
}
