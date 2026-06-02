using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class NodeRuntimeStateDocument
    {
        public string schemaVersion;
        public string runtimeStateId;
        public string generatedAt;
        public string runtimeStateHash;
        public NodeRuntimeStateSource source = new NodeRuntimeStateSource();
        public NodeRuntimeRefreshPolicy refreshPolicy = new NodeRuntimeRefreshPolicy();
        public NodeRuntimeManifestRef manifestRef = new NodeRuntimeManifestRef();
        public NodeRuntimeStateEntry[] nodes = Array.Empty<NodeRuntimeStateEntry>();

        public NodeRuntimeStateEntry FindNode(string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId) || nodes == null)
            {
                return null;
            }

            for (var i = 0; i < nodes.Length; i++)
            {
                var node = nodes[i];
                if (node != null && string.Equals(node.id, nodeId, StringComparison.OrdinalIgnoreCase))
                {
                    return node;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class NodeRuntimeStateSource
    {
        public string producer;
        public string truthRule;
        public string collectionMode;
        public string[] notes = Array.Empty<string>();
    }

    [Serializable]
    public sealed class NodeRuntimeManifestRef
    {
        public string manifestId;
        public string manifestHash;
        public string manifestGeneratedAt;
        public string manifestPath;
    }

    [Serializable]
    public sealed class NodeRuntimeRefreshPolicy
    {
        public string id;
        public string mode;
        public int cadenceSeconds;
        public int staleAfterSeconds;
        public string mutationSafety;
        public string generatedBy;
        public string sourceCommand;
        public string[] notes = Array.Empty<string>();
    }

    [Serializable]
    public sealed class NodeRuntimeStateEntry
    {
        public string id;
        public string displayName;
        public NodeStaticRuntimeRef staticRef = new NodeStaticRuntimeRef();
        public NodeLiveState liveState = new NodeLiveState();
        public NodeRuntimeRefreshStatus refreshStatus = new NodeRuntimeRefreshStatus();
        public RuntimeSignal[] signals = Array.Empty<RuntimeSignal>();
        public ReadOnlyDuty[] readOnlyDuties = Array.Empty<ReadOnlyDuty>();
        public RuntimeDelta[] deltas = Array.Empty<RuntimeDelta>();

        public RuntimeSignal PrimaryLiveSignal()
        {
            if (signals == null)
            {
                return null;
            }

            RuntimeSignal fallback = null;
            for (var i = 0; i < signals.Length; i++)
            {
                var signal = signals[i];
                if (signal == null)
                {
                    continue;
                }

                fallback ??= signal;
                if (string.Equals(signal.truthStatus, "live_observation", StringComparison.OrdinalIgnoreCase))
                {
                    return signal;
                }
            }

            return fallback;
        }

        public ReadOnlyDuty PrimaryDuty()
        {
            if (readOnlyDuties == null)
            {
                return null;
            }

            for (var i = 0; i < readOnlyDuties.Length; i++)
            {
                if (readOnlyDuties[i] != null)
                {
                    return readOnlyDuties[i];
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class NodeStaticRuntimeRef
    {
        public string manifestNodeId;
        public string repoPath;
        public string branchAtManifest;
        public string commitAtManifest;
        public string manifestStatus;
        public string manifestRepoHealthState;
        public int manifestDirtyCount;
        public string manifestShipClass;
        public string manifestNodeType;
        public string manifestRarity;
    }

    [Serializable]
    public sealed class NodeLiveState
    {
        public string overall;
        public string truthStatus;
        public string confidence;
        public string lastObservedAt;
        public string summary;
    }

    [Serializable]
    public sealed class NodeRuntimeRefreshStatus
    {
        public string policyId;
        public string observedAt;
        public string nextRefreshAfter;
        public string staleAt;
        public int staleAfterSeconds;
        public string freshness;
        public string commandSafety;
        public string lastRefreshCommand;
        public string summary;
    }

    [Serializable]
    public sealed class RuntimeSignal
    {
        public string id;
        public string kind;
        public string truthStatus;
        public string observedAt;
        public string source;
        public int severity;
        public string summary;
        public int staleAfterSeconds;
        public RuntimeLink[] links = Array.Empty<RuntimeLink>();
    }

    [Serializable]
    public sealed class ReadOnlyDuty
    {
        public string id;
        public string label;
        public string status;
        public string truthStatus;
        public string commandSafety;
        public string lastRunAt;
        public string source;
        public string summary;
        public string outputSummary;
        public string[] signals = Array.Empty<string>();
    }

    [Serializable]
    public sealed class RuntimeDelta
    {
        public string field;
        public string truthStatus;
        public string summary;
    }

    [Serializable]
    public sealed class RuntimeLink
    {
        public string label;
        public string href;
    }

    [DisallowMultipleComponent]
    public sealed class NodeRuntimeStateLoader : MonoBehaviour
    {
        private const string GeneratedRuntimeStatePath = "Assets/HapaBlackHorizon/Data/Generated/node_runtime_state.json";
        private const string SampleRuntimeStatePath = "Assets/HapaBlackHorizon/Data/Generated/node_runtime_state_sample.json";

        [SerializeField] private TextAsset runtimeStateAsset;
        [SerializeField] private string[] runtimeStateSearchPaths =
        {
            GeneratedRuntimeStatePath,
            SampleRuntimeStatePath
        };

        public NodeRuntimeStateDocument CurrentRuntimeState { get; private set; }
        public string LoadedRuntimeStatePath { get; private set; }
        public bool HasRuntimeState => CurrentRuntimeState?.nodes != null && CurrentRuntimeState.nodes.Length > 0;

        public NodeRuntimeStateDocument LoadRuntimeState(bool required = false)
        {
            string json = null;
            LoadedRuntimeStatePath = null;

            if (runtimeStateAsset != null)
            {
                json = runtimeStateAsset.text;
                LoadedRuntimeStatePath = runtimeStateAsset.name;
            }
            else
            {
                json = ReadFirstAvailableRuntimeState(out var sourcePath);
                LoadedRuntimeStatePath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentRuntimeState = null;
                if (required)
                {
                    throw new FileNotFoundException(
                        "No node runtime state found. Expected generated data at " + GeneratedRuntimeStatePath +
                        " or sample data at " + SampleRuntimeStatePath + ".");
                }

                return null;
            }

            CurrentRuntimeState = JsonUtility.FromJson<NodeRuntimeStateDocument>(json);
            Normalize(CurrentRuntimeState);
            return CurrentRuntimeState;
        }

        public NodeRuntimeStateEntry FindNodeState(string nodeId)
        {
            return CurrentRuntimeState?.FindNode(nodeId);
        }

        private string ReadFirstAvailableRuntimeState(out string sourcePath)
        {
            EnsureSearchPaths();

            foreach (var candidate in runtimeStateSearchPaths)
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
            if (runtimeStateSearchPaths != null && runtimeStateSearchPaths.Length > 0)
            {
                return;
            }

            runtimeStateSearchPaths = new[]
            {
                GeneratedRuntimeStatePath,
                SampleRuntimeStatePath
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

        private static void Normalize(NodeRuntimeStateDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Node runtime state JSON could not be parsed.");
            }

            document.source ??= new NodeRuntimeStateSource();
            document.refreshPolicy ??= new NodeRuntimeRefreshPolicy();
            document.manifestRef ??= new NodeRuntimeManifestRef();
            document.nodes ??= Array.Empty<NodeRuntimeStateEntry>();

            for (var i = 0; i < document.nodes.Length; i++)
            {
                var node = document.nodes[i] ?? new NodeRuntimeStateEntry();
                document.nodes[i] = node;
                node.staticRef ??= new NodeStaticRuntimeRef();
                node.liveState ??= new NodeLiveState();
                node.refreshStatus ??= new NodeRuntimeRefreshStatus();
                node.signals ??= Array.Empty<RuntimeSignal>();
                node.readOnlyDuties ??= Array.Empty<ReadOnlyDuty>();
                node.deltas ??= Array.Empty<RuntimeDelta>();
            }
        }
    }
}
