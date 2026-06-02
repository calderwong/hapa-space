using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class OrbitEpicClockDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public OrbitEpicClockSource source = new OrbitEpicClockSource();
        public OrbitEpicState epic = new OrbitEpicState();
        public OrbitEpicTaskCounts taskCounts = new OrbitEpicTaskCounts();
        public OrbitEpicSignal[] signals = Array.Empty<OrbitEpicSignal>();
    }

    [Serializable]
    public sealed class OrbitEpicClockSource
    {
        public string producer;
        public string eventLogPath;
        public string truthStatus;
        public string rule;
        public int eventCount;
    }

    [Serializable]
    public sealed class OrbitEpicState
    {
        public string id;
        public string label;
        public int orbitIndex;
        public float progressFraction;
        public float phaseDegrees;
        public float timeDilationMultiplier;
        public string summary;
    }

    [Serializable]
    public sealed class OrbitEpicTaskCounts
    {
        public int total;
        public int done;
        public int review;
        public int backlog;
        public int ready;
        public int inProgress;
        public int blocked;
    }

    [Serializable]
    public sealed class OrbitEpicSignal
    {
        public string id;
        public string label;
        public float value;
        public string summary;
        public string truthStatus;
    }

    [DisallowMultipleComponent]
    public sealed class OrbitEpicClockLoader : MonoBehaviour
    {
        private const string GeneratedClockPath = "Assets/HapaBlackHorizon/Data/Generated/orbit_epic_clock.json";

        [SerializeField] private TextAsset clockAsset;
        [SerializeField] private string[] clockSearchPaths =
        {
            GeneratedClockPath
        };

        public OrbitEpicClockDocument CurrentClock { get; private set; }
        public string LoadedClockPath { get; private set; }
        public bool HasClock => CurrentClock?.epic != null && CurrentClock.taskCounts != null;

        public OrbitEpicClockDocument LoadClock(bool required = false)
        {
            string json = null;
            LoadedClockPath = null;

            if (clockAsset != null)
            {
                json = clockAsset.text;
                LoadedClockPath = clockAsset.name;
            }
            else
            {
                json = ReadFirstAvailable(out var sourcePath);
                LoadedClockPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentClock = null;
                if (required)
                {
                    throw new FileNotFoundException("No orbit epic clock found at " + GeneratedClockPath + ".");
                }

                return null;
            }

            CurrentClock = JsonUtility.FromJson<OrbitEpicClockDocument>(json);
            Normalize(CurrentClock);
            return CurrentClock;
        }

        private string ReadFirstAvailable(out string sourcePath)
        {
            EnsureSearchPaths();
            foreach (var candidate in clockSearchPaths)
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
            if (clockSearchPaths != null && clockSearchPaths.Length > 0)
            {
                return;
            }

            clockSearchPaths = new[] { GeneratedClockPath };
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

        private static void Normalize(OrbitEpicClockDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Orbit epic clock JSON could not be parsed.");
            }

            document.source ??= new OrbitEpicClockSource();
            document.epic ??= new OrbitEpicState();
            document.taskCounts ??= new OrbitEpicTaskCounts();
            document.signals ??= Array.Empty<OrbitEpicSignal>();
            document.epic.progressFraction = Mathf.Clamp01(document.epic.progressFraction);
            document.epic.timeDilationMultiplier = Mathf.Max(1f, document.epic.timeDilationMultiplier);
        }
    }
}
