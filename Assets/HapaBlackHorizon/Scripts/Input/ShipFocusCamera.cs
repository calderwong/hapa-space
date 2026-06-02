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

            var bounds = BuildBounds(targetShip.transform);
            var targetPoint = targetShip.FocusAnchor == null ? bounds.center : targetShip.FocusAnchor.position;
            var radius = Mathf.Max(1f, bounds.extents.magnitude);
            var distance = Mathf.Max(minimumDistance, focusDistance + radius);
            var direction = -targetShip.transform.forward;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.01f)
            {
                direction = controlledCamera.transform.position - targetPoint;
                direction.y = 0f;
            }

            direction.Normalize();

            var desiredPosition = targetPoint + direction * distance + Vector3.up * focusHeight;
            var lookTarget = targetPoint;
            var desiredRotation = Quaternion.LookRotation(lookTarget - desiredPosition, Vector3.up);

            if (snapNextFrame)
            {
                controlledCamera.transform.SetPositionAndRotation(desiredPosition, desiredRotation);
                positionVelocity = Vector3.zero;
                snapNextFrame = false;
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

        private static Bounds BuildBounds(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            var foundRenderer = false;
            var bounds = new Bounds(root.position, Vector3.one);
            if (renderers.Length > 0)
            {
                for (var i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] == null || renderers[i].GetComponent<TextMesh>() != null)
                    {
                        continue;
                    }

                    if (!foundRenderer)
                    {
                        bounds = renderers[i].bounds;
                        foundRenderer = true;
                        continue;
                    }

                    bounds.Encapsulate(renderers[i].bounds);
                }

                if (foundRenderer)
                {
                    return bounds;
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
