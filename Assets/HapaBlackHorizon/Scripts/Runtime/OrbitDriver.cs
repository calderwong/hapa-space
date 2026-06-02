using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class OrbitDriver : MonoBehaviour
    {
        [SerializeField] private Transform center;
        [SerializeField] private float radius = 42f;
        [SerializeField] private float periodSeconds = 180f;
        [SerializeField] private float phase;
        [SerializeField] private int lane = 1;
        [SerializeField] private float laneHeight = 2.5f;

        public float Radius => radius;
        public int Lane => lane;

        public void Configure(Transform orbitCenter, FleetOrbit orbit, float heightPerLane)
        {
            center = orbitCenter;
            laneHeight = Mathf.Max(0f, heightPerLane);

            if (orbit != null)
            {
                lane = Mathf.Max(0, orbit.lane);
                radius = Mathf.Max(1f, orbit.radius);
                periodSeconds = Mathf.Max(1f, orbit.periodSeconds);
                phase = orbit.phase;
            }

            ApplyPosition(Time.time);
        }

        private void Update()
        {
            ApplyPosition(Time.time);
        }

        private void ApplyPosition(float timeSeconds)
        {
            var pivot = center == null ? Vector3.zero : center.position;
            var normalizedOrbit = Mathf.Repeat(phase + timeSeconds / Mathf.Max(1f, periodSeconds), 1f);
            var angle = normalizedOrbit * Mathf.PI * 2f;
            var y = (lane - 1) * laneHeight;
            var offset = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);

            transform.position = pivot + offset;

            var tangent = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            if (tangent.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(tangent.normalized, Vector3.up);
            }
        }
    }
}
