using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class UnityGeneratedDataHubDocument
    {
        public string schemaVersion;
        public string hubId;
        public string generatedAt;
        public string truthStatus;
        public UnityGeneratedDataHubSummary summary = new UnityGeneratedDataHubSummary();
        public UnityGeneratedDataHubArtifact[] artifacts = Array.Empty<UnityGeneratedDataHubArtifact>();
        public UnityGeneratedDataHubBlockedItem[] blockedItems = Array.Empty<UnityGeneratedDataHubBlockedItem>();
        public UnityGeneratedDataHubSafety safety = new UnityGeneratedDataHubSafety();

        public UnityGeneratedDataHubArtifact FindArtifact(string artifactId)
        {
            if (string.IsNullOrWhiteSpace(artifactId) || artifacts == null)
            {
                return null;
            }

            for (var i = 0; i < artifacts.Length; i++)
            {
                var artifact = artifacts[i];
                if (artifact != null && string.Equals(artifact.id, artifactId, StringComparison.OrdinalIgnoreCase))
                {
                    return artifact;
                }
            }

            return null;
        }

        public int CountTruthLane(string truthLane)
        {
            var count = 0;
            if (string.IsNullOrWhiteSpace(truthLane) || artifacts == null)
            {
                return count;
            }

            for (var i = 0; i < artifacts.Length; i++)
            {
                if (artifacts[i] != null &&
                    string.Equals(artifacts[i].truthLane, truthLane, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }
    }

    [Serializable]
    public sealed class UnityGeneratedDataHubSummary
    {
        public int artifactCount;
        public int unityCopiedArtifactCount;
        public int missingSourceCount;
        public int mismatchedUnityCopyCount;
        public int blockedItemCount;
        public bool operatorReady;
    }

    [Serializable]
    public sealed class UnityGeneratedDataHubArtifact
    {
        public string id;
        public string title;
        public string category;
        public string truthLane;
        public UnityGeneratedDataHubVisualState visualState = new UnityGeneratedDataHubVisualState();
        public string sourcePath;
        public bool sourceExists;
        public string sourceHash;
        public string unityPath;
        public bool unityCopyExists;
        public string unityCopyHash;
        public bool unityCopyMatchesSource;
        public string schemaVersion;
        public string generatedAt;
        public string truthStatus;
        public UnityGeneratedDataHubArtifactSummary summary = new UnityGeneratedDataHubArtifactSummary();
        public string operatorHint;
    }

    [Serializable]
    public sealed class UnityGeneratedDataHubArtifactSummary
    {
        public int events;
        public int review;
        public int nodes;
        public bool phoneLinked;
        public int beats;
        public int required;
        public int checklist;
        public int forbiddenClaims;
        public int operations;
        public int dryRun;
        public int targetClasses;
        public int secrets;
        public int liveCalls;
        public int specified;
        public int runtimeShips;
        public int prototypeShips;
        public int walkable;
        public int unityRuntime;
        public int unityPending;
        public int fullParity;
    }

    [Serializable]
    public sealed class UnityGeneratedDataHubVisualState
    {
        public string label;
        public string accent;
        public string panel;
        public int sort;
    }

    [Serializable]
    public sealed class UnityGeneratedDataHubBlockedItem
    {
        public string id;
        public string title;
        public string truthLane;
        public string reason;
        public string requiredEvidence;
    }

    [Serializable]
    public sealed class UnityGeneratedDataHubSafety
    {
        public bool repoMutationEnabled;
        public bool serviceExecutionEnabled;
        public bool credentialAccessEnabled;
        public bool prefabWritesEnabled;
        public bool persistentSceneMutationEnabled;
        public bool generatedAssetPromotionEnabled;
        public bool unityGeneratedDataCopyOnly;
    }

    [DisallowMultipleComponent]
    public sealed class UnityGeneratedDataHubLoader : MonoBehaviour
    {
        private const string GeneratedDataHubPath = "Assets/HapaBlackHorizon/Data/Generated/unity_generated_data_hub.json";

        [SerializeField] private TextAsset dataHubAsset;
        [SerializeField] private string[] dataHubSearchPaths =
        {
            GeneratedDataHubPath
        };

        public UnityGeneratedDataHubDocument CurrentHub { get; private set; }
        public string LoadedDataHubPath { get; private set; }
        public bool HasDataHub => CurrentHub?.artifacts != null && CurrentHub.artifacts.Length > 0;

        public UnityGeneratedDataHubDocument LoadDataHub(bool required = false)
        {
            string json = null;
            LoadedDataHubPath = null;

            if (dataHubAsset != null)
            {
                json = dataHubAsset.text;
                LoadedDataHubPath = dataHubAsset.name;
            }
            else
            {
                json = ReadFirstAvailableDataHub(out var sourcePath);
                LoadedDataHubPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentHub = null;
                if (required)
                {
                    throw new FileNotFoundException("No Unity generated data hub found. Expected " + GeneratedDataHubPath + ".");
                }

                return null;
            }

            CurrentHub = JsonUtility.FromJson<UnityGeneratedDataHubDocument>(json);
            Normalize(CurrentHub);
            return CurrentHub;
        }

        public UnityGeneratedDataHubArtifact FindArtifact(string artifactId)
        {
            return CurrentHub?.FindArtifact(artifactId);
        }

        private string ReadFirstAvailableDataHub(out string sourcePath)
        {
            EnsureSearchPaths();

            foreach (var candidate in dataHubSearchPaths)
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
            if (dataHubSearchPaths != null && dataHubSearchPaths.Length > 0)
            {
                return;
            }

            dataHubSearchPaths = new[]
            {
                GeneratedDataHubPath
            };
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

        private static void Normalize(UnityGeneratedDataHubDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Unity generated data hub JSON could not be parsed.");
            }

            document.summary ??= new UnityGeneratedDataHubSummary();
            document.artifacts ??= Array.Empty<UnityGeneratedDataHubArtifact>();
            document.blockedItems ??= Array.Empty<UnityGeneratedDataHubBlockedItem>();
            document.safety ??= new UnityGeneratedDataHubSafety();

            for (var i = 0; i < document.artifacts.Length; i++)
            {
                var artifact = document.artifacts[i] ?? new UnityGeneratedDataHubArtifact();
                document.artifacts[i] = artifact;
                artifact.visualState ??= new UnityGeneratedDataHubVisualState();
                artifact.summary ??= new UnityGeneratedDataHubArtifactSummary();
            }

            for (var i = 0; i < document.blockedItems.Length; i++)
            {
                document.blockedItems[i] ??= new UnityGeneratedDataHubBlockedItem();
            }
        }
    }
}
