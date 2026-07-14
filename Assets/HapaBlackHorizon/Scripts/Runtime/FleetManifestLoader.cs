using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class FleetManifest
    {
        public string schemaVersion;
        public string compilerVersion;
        public string manifestId;
        public string demoWave;
        public string demoGoal;
        public string generatedAt;
        public FleetManifestSource source = new FleetManifestSource();
        public FleetNode[] nodes = Array.Empty<FleetNode>();
        public FleetDependency[] dependencies = Array.Empty<FleetDependency>();
    }

    [Serializable]
    public sealed class FleetManifestSource
    {
        public string nodeMapPath;
        public string designPassPath;
        public string boardProjectId;
        public string boardCheckpointSource;
        public string truthRule;
        public string note;
        public string manifestOwner;
    }

    [Serializable]
    public sealed class FleetNode
    {
        public string id;
        public string displayName;
        public string repoPath;
        public string branch;
        public string commit;
        public string nodeType;
        public string shipClass;
        public string rarity;
        public string status;
        public string locationId;
        public string locationRole;
        public string locationKind;
        public string exteriorAssetKey;
        public string interiorTheme;
        public string desktopFallback;
        public string truthStatus;
        public string[] panelIds = Array.Empty<string>();
        public string[] phoneActions = Array.Empty<string>();
        public FleetRepoHealth repoHealth = new FleetRepoHealth();
        public FleetStats stats = new FleetStats();
        public FleetStatProfile statProfile;
        public string[] rooms = Array.Empty<string>();
        public string[] duties = Array.Empty<string>();
        public FleetOrbit orbit = new FleetOrbit();
        public FleetVisual visual = new FleetVisual();
        public FleetProvenance provenance = new FleetProvenance();

        public string DisplayLabel => string.IsNullOrWhiteSpace(displayName) ? id : displayName;
    }

    [Serializable]
    public sealed class FleetRepoHealth
    {
        public string state;
        public int severity;
        public int dirtyCount;
        public string[] statusSample = Array.Empty<string>();
    }

    [Serializable]
    public sealed class FleetStats
    {
        public int size;
        public int mass;
        public int energy;
        public int armor;
        public int sensors;
        public int cargo;
        public int thrust;
        public int crewCapacity;
        public int complexity;
        public int alignment;
    }

    [Serializable]
    public sealed class FleetStatProfile
    {
        public string version;
        public string roleProfile;
        public string sourceSnapshotId;
        public string[] sourceBasis = Array.Empty<string>();
        public FleetStats roleBaseStats = new FleetStats();
        public FleetStatSignals signals = new FleetStatSignals();
        public FleetStatThresholds thresholds = new FleetStatThresholds();
        public FleetFocusStats focusStats = new FleetFocusStats();
        public FleetStats unitStats = new FleetStats();
        public FleetStatProvenance[] provenance = Array.Empty<FleetStatProvenance>();
    }

    [Serializable]
    public sealed class FleetStatSignals
    {
        public int fileCount;
        public int byteCount;
        public int markdownFileCount;
        public int testLikeFileCount;
        public int sourceLikeFileCount;
        public int packageScriptCount;
        public int dependencyCount;
        public int readmeLineCount;
        public int roomCount;
        public int dutyCount;
        public int dirtySeverity;
    }

    [Serializable]
    public sealed class FleetStatThresholds
    {
        public int fileScale;
        public int cargoScale;
        public int docsScale;
        public int testScale;
        public int packageScale;
        public int sourceScale;
        public int readmeBonus;
    }

    [Serializable]
    public sealed class FleetFocusStats
    {
        public FleetFocusStat mass = new FleetFocusStat();
        public FleetFocusStat energy = new FleetFocusStat();
        public FleetFocusStat armor = new FleetFocusStat();
        public FleetFocusStat crewCapacity = new FleetFocusStat();
        public FleetFocusStat dutyPressure = new FleetFocusStat();
    }

    [Serializable]
    public sealed class FleetFocusStat
    {
        public int value;
        public string basis;
        public string[] inputs = Array.Empty<string>();
    }

    [Serializable]
    public sealed class FleetStatProvenance
    {
        public string sourceId;
        public string classification;
        public string evidence;
    }

    [Serializable]
    public sealed class FleetOrbit
    {
        public int lane;
        public float radius;
        public float periodSeconds;
        public float phase;
    }

    [Serializable]
    public sealed class FleetVisual
    {
        public string palette;
        public string prefabHint;
        public string kitFamily;
    }

    [Serializable]
    public sealed class FleetProvenance
    {
        public string nodeMapRole;
        public string metricsSnapshotId;
    }

    [Serializable]
    public sealed class FleetDependency
    {
        public string from;
        public string to;
        public string type;
    }

    [DisallowMultipleComponent]
    public sealed class FleetManifestLoader : MonoBehaviour
    {
        private const string Bh9LovableDemoManifestPath = "Assets/HapaBlackHorizon/Data/Generated/bh9_lovable_demo_manifest.json";
        private const string BlueGeneratedManifestPath = "Assets/HapaBlackHorizon/Data/Generated/fleet_manifest.json";
        private const string RedTemporaryManifestPath = "Assets/HapaBlackHorizon/Data/RedTemporary/temporary_fleet_manifest.json";

        [SerializeField] private TextAsset manifestAsset;
        [SerializeField] private string[] manifestSearchPaths =
        {
            Bh9LovableDemoManifestPath,
            BlueGeneratedManifestPath,
            RedTemporaryManifestPath
        };

        public FleetManifest CurrentManifest { get; private set; }
        public string LoadedManifestPath { get; private set; }
        public bool LoadedTemporaryManifest { get; private set; }

        public FleetManifest LoadManifest()
        {
            string json = null;
            LoadedManifestPath = null;

            if (manifestAsset != null)
            {
                json = manifestAsset.text;
                LoadedManifestPath = manifestAsset.name;
            }
            else
            {
                json = ReadFirstAvailableManifest(out var sourcePath);
                LoadedManifestPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                throw new FileNotFoundException(
                    "No fleet manifest found. Expected Blue output at " + BlueGeneratedManifestPath +
                    " or Red temporary data at " + RedTemporaryManifestPath + ".");
            }

            CurrentManifest = JsonUtility.FromJson<FleetManifest>(json);
            NormalizeManifest(CurrentManifest);
            LoadedTemporaryManifest = IsTemporaryManifest(LoadedManifestPath, CurrentManifest);
            Debug.Log($"[Hapa Black Horizon] Loaded fleet manifest '{LoadedManifestPath}' with {CurrentManifest.nodes.Length} nodes.");
            return CurrentManifest;
        }

        private string ReadFirstAvailableManifest(out string sourcePath)
        {
            EnsureSearchPaths();

            foreach (var candidate in manifestSearchPaths)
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
            var merged = new List<string>();
            AddManifestSearchPath(merged, Bh9LovableDemoManifestPath);
            AddManifestSearchPath(merged, BlueGeneratedManifestPath);
            AddManifestSearchPath(merged, RedTemporaryManifestPath);

            if (manifestSearchPaths != null)
            {
                for (var i = 0; i < manifestSearchPaths.Length; i++)
                {
                    AddManifestSearchPath(merged, manifestSearchPaths[i]);
                }
            }

            manifestSearchPaths = merged.ToArray();
        }

        private static void AddManifestSearchPath(List<string> paths, string candidate)
        {
            if (paths == null || string.IsNullOrWhiteSpace(candidate))
            {
                return;
            }

            for (var i = 0; i < paths.Count; i++)
            {
                if (string.Equals(paths[i], candidate, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            paths.Add(candidate);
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

        private static void NormalizeManifest(FleetManifest manifest)
        {
            if (manifest == null)
            {
                throw new InvalidDataException("Fleet manifest JSON could not be parsed.");
            }

            manifest.source ??= new FleetManifestSource();
            manifest.nodes ??= Array.Empty<FleetNode>();
            manifest.dependencies ??= Array.Empty<FleetDependency>();

            for (var i = 0; i < manifest.nodes.Length; i++)
            {
                var node = manifest.nodes[i] ?? new FleetNode();
                manifest.nodes[i] = node;

                if (string.IsNullOrWhiteSpace(node.id))
                {
                    node.id = "node-" + i;
                }

                if (string.IsNullOrWhiteSpace(node.displayName))
                {
                    node.displayName = node.id;
                }

                if (string.IsNullOrWhiteSpace(node.shipClass))
                {
                    node.shipClass = "Utility Skiff";
                }

                if (string.IsNullOrWhiteSpace(node.status))
                {
                    node.status = "unknown";
                }

                node.repoHealth ??= new FleetRepoHealth();
                node.repoHealth.statusSample ??= Array.Empty<string>();
                node.stats ??= new FleetStats();
                NormalizeStatProfile(node.statProfile);
                node.panelIds ??= Array.Empty<string>();
                node.phoneActions ??= Array.Empty<string>();
                node.rooms ??= Array.Empty<string>();
                node.duties ??= Array.Empty<string>();
                node.orbit ??= new FleetOrbit();
                node.visual ??= new FleetVisual();
                node.provenance ??= new FleetProvenance();

                if (node.orbit.radius <= 0f)
                {
                    node.orbit.radius = 32f + i * 4f;
                }

                if (node.orbit.periodSeconds <= 0f)
                {
                    node.orbit.periodSeconds = 120f + i * 12f;
                }
            }
        }

        private static void NormalizeStatProfile(FleetStatProfile profile)
        {
            if (profile == null)
            {
                return;
            }

            profile.sourceBasis ??= Array.Empty<string>();
            profile.roleBaseStats ??= new FleetStats();
            profile.signals ??= new FleetStatSignals();
            profile.thresholds ??= new FleetStatThresholds();
            profile.focusStats ??= new FleetFocusStats();
            profile.focusStats.mass ??= new FleetFocusStat();
            profile.focusStats.energy ??= new FleetFocusStat();
            profile.focusStats.armor ??= new FleetFocusStat();
            profile.focusStats.crewCapacity ??= new FleetFocusStat();
            profile.focusStats.dutyPressure ??= new FleetFocusStat();
            NormalizeFocusStat(profile.focusStats.mass);
            NormalizeFocusStat(profile.focusStats.energy);
            NormalizeFocusStat(profile.focusStats.armor);
            NormalizeFocusStat(profile.focusStats.crewCapacity);
            NormalizeFocusStat(profile.focusStats.dutyPressure);
            profile.unitStats ??= new FleetStats();
            profile.provenance ??= Array.Empty<FleetStatProvenance>();
            for (var i = 0; i < profile.provenance.Length; i++)
            {
                profile.provenance[i] ??= new FleetStatProvenance();
            }
        }

        private static void NormalizeFocusStat(FleetFocusStat focusStat)
        {
            if (focusStat == null)
            {
                return;
            }

            focusStat.inputs ??= Array.Empty<string>();
        }

        private static bool IsTemporaryManifest(string sourcePath, FleetManifest manifest)
        {
            if (!string.IsNullOrWhiteSpace(sourcePath) &&
                sourcePath.IndexOf("RedTemporary", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            var owner = manifest?.source?.manifestOwner;
            var note = manifest?.source?.note;
            return ContainsTemporaryMarker(owner) || ContainsTemporaryMarker(note) ||
                   ContainsTemporaryMarker(manifest?.compilerVersion);
        }

        private static bool ContainsTemporaryMarker(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   value.IndexOf("temporary", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
