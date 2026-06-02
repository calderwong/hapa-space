using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class HapaCanonScenePulse : MonoBehaviour
    {
        [SerializeField] private Transform artifactCore;
        [SerializeField] private Transform artifactRing;
        [SerializeField] private Transform operationsBlackHole;
        [SerializeField] private Transform archiveBlackHole;
        [SerializeField] private Transform epicClockNeedle;
        [SerializeField] private Transform[] artifactClaimMarkers = System.Array.Empty<Transform>();
        [SerializeField] private TextMesh epicClockLabel;
        [SerializeField] private float artifactRotationSpeed = 34f;
        [SerializeField] private float ringRotationSpeed = -18f;
        [SerializeField] private float blackHoleRotationSpeed = 12f;
        [SerializeField] private float orbitPeriodSeconds = 240f;
        [SerializeField] private OrbitEpicClockDocument epicClock;

        public float OrbitProgress { get; private set; }
        public float TimeDilationDelta { get; private set; }
        public bool HasEpicClockData => epicClock?.epic != null;
        public float DataProgressFraction => HasEpicClockData ? Mathf.Clamp01(epicClock.epic.progressFraction) : 0f;
        public int DataTotalTasks => epicClock?.taskCounts?.total ?? 0;
        public int DataBlockedTasks => epicClock?.taskCounts?.blocked ?? 0;

        public void Configure(
            Transform artifact,
            Transform ring,
            Transform operationsHorizon,
            Transform archiveHorizon,
            TextMesh clockLabel,
            float periodSeconds,
            OrbitEpicClockDocument clockDocument = null,
            Transform clockNeedle = null,
            Transform[] claimMarkers = null)
        {
            artifactCore = artifact;
            artifactRing = ring;
            operationsBlackHole = operationsHorizon;
            archiveBlackHole = archiveHorizon;
            epicClockLabel = clockLabel;
            epicClockNeedle = clockNeedle;
            artifactClaimMarkers = claimMarkers ?? System.Array.Empty<Transform>();
            orbitPeriodSeconds = Mathf.Max(30f, periodSeconds);
            epicClock = clockDocument;
            TimeDilationDelta = HasEpicClockData ? Mathf.Max(1f, epicClock.epic.timeDilationMultiplier) : 1f;
            UpdateClockText();
        }

        public void SetEpicClock(OrbitEpicClockDocument clockDocument)
        {
            epicClock = clockDocument;
            UpdateClockText();
        }

        private void Update()
        {
            var delta = Time.deltaTime;

            if (artifactCore != null)
            {
                artifactCore.Rotate(Vector3.up, artifactRotationSpeed * delta, Space.World);
                artifactCore.Rotate(Vector3.forward, artifactRotationSpeed * 0.35f * delta, Space.Self);
            }

            if (artifactRing != null)
            {
                artifactRing.Rotate(Vector3.up, ringRotationSpeed * delta, Space.World);
            }

            if (operationsBlackHole != null)
            {
                operationsBlackHole.Rotate(Vector3.up, blackHoleRotationSpeed * delta, Space.World);
            }

            if (archiveBlackHole != null)
            {
                archiveBlackHole.Rotate(Vector3.up, -blackHoleRotationSpeed * 0.82f * delta, Space.World);
            }

            var liveSweep = Mathf.Repeat(Time.time / orbitPeriodSeconds, 1f);
            if (HasEpicClockData)
            {
                OrbitProgress = Mathf.Repeat(DataProgressFraction + liveSweep * 0.015f, 1f);
                TimeDilationDelta = Mathf.Max(1f, epicClock.epic.timeDilationMultiplier) +
                                    Mathf.Abs(Mathf.Sin(liveSweep * Mathf.PI * 2f)) * 0.35f;
            }
            else
            {
                OrbitProgress = liveSweep;
                TimeDilationDelta = 1f + Mathf.Abs(Mathf.Sin(OrbitProgress * Mathf.PI * 2f)) * 4.2f;
            }

            UpdateClockNeedle();
            UpdateClaimMarkers(liveSweep);
            UpdateClockText();
        }

        private void UpdateClockNeedle()
        {
            if (epicClockNeedle == null)
            {
                return;
            }

            epicClockNeedle.localRotation = Quaternion.Euler(0f, 0f, -OrbitProgress * 360f);
        }

        private void UpdateClaimMarkers(float liveSweep)
        {
            if (artifactClaimMarkers == null)
            {
                return;
            }

            for (var i = 0; i < artifactClaimMarkers.Length; i++)
            {
                var marker = artifactClaimMarkers[i];
                if (marker == null)
                {
                    continue;
                }

                var pulse = 1f + Mathf.Sin((liveSweep + i * 0.5f) * Mathf.PI * 2f) * 0.12f;
                marker.localScale = new Vector3(pulse, 1f + (pulse - 1f) * 0.45f, pulse);
                marker.Rotate(Vector3.up, (18f + i * 7f) * Time.deltaTime, Space.Self);
            }
        }

        private void UpdateClockText()
        {
            if (epicClockLabel == null)
            {
                return;
            }

            if (HasEpicClockData)
            {
                var epic = epicClock.epic;
                var counts = epicClock.taskCounts;
                var orbitPercent = Mathf.RoundToInt(DataProgressFraction * 100f);
                epicClockLabel.text = "EPIC ORBIT " + Mathf.Max(1, epic.orbitIndex).ToString("00") + "\n" +
                                      "progress " + orbitPercent + "% / done " + counts.done + "/" + counts.total + "\n" +
                                      "review " + counts.review + " / block " + counts.blocked + " / x" + TimeDilationDelta.ToString("0.0");
                return;
            }

            var fallbackPercent = Mathf.RoundToInt(OrbitProgress * 100f);
            epicClockLabel.text = "EPIC ORBIT 01\n" +
                                  "progress " + fallbackPercent + "%\n" +
                                  "dilation x" + TimeDilationDelta.ToString("0.0");
        }
    }
}
