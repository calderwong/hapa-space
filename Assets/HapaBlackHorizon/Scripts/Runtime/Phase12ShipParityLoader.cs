using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class Phase12ShipParityDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public string truthStatus;
        public string phase;
        public string taskId;
        public Phase12ShipParitySummary summary = new Phase12ShipParitySummary();
        public Phase12RequiredShipSystem[] requiredShipSystems = Array.Empty<Phase12RequiredShipSystem>();
        public Phase12ShipParitySafety safety = new Phase12ShipParitySafety();
        public Phase12ShipParityNode[] nodes = Array.Empty<Phase12ShipParityNode>();

        public Phase12ShipParityNode FindNode(string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId) || nodes == null)
            {
                return null;
            }

            for (var i = 0; i < nodes.Length; i++)
            {
                var node = nodes[i];
                if (node != null && string.Equals(node.nodeId, nodeId, StringComparison.OrdinalIgnoreCase))
                {
                    return node;
                }
            }

            return null;
        }

        public int CountCurrentTier(string tier)
        {
            var count = 0;
            if (string.IsNullOrWhiteSpace(tier) || nodes == null)
            {
                return count;
            }

            for (var i = 0; i < nodes.Length; i++)
            {
                if (nodes[i] != null &&
                    string.Equals(nodes[i].currentParityTier, tier, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }
    }

    [Serializable]
    public sealed class Phase12ShipParitySummary
    {
        public int nodeCount;
        public int functionallySpecifiedCount;
        public int runtimeShipCount;
        public int prototypeShipCount;
        public int buildableCardCount;
        public int walkableInteriorCount;
        public int webParityInspectableCount;
        public int unityRuntimeFunctionalCount;
        public int unityRuntimePendingCount;
        public int fullParityVerifiedCount;
        public int requiredSystemCount;
        public int averageParityScore;
        public int canonPromotedCount;
        public int generatedAssetPromotedCount;
    }

    [Serializable]
    public sealed class Phase12RequiredShipSystem
    {
        public string id;
        public string label;
        public string description;
    }

    [Serializable]
    public sealed class Phase12ShipParitySafety
    {
        public int canonPromotions;
        public int generatedAssetPromotions;
        public bool doNotClaimAllUnityWalkable;
        public bool doNotClaimFullParityYet;
        public bool physicalPhoneAcceptanceRequiredForPhoneParity;
    }

    [Serializable]
    public sealed class Phase12ShipParityNode
    {
        public string nodeId;
        public string displayName;
        public string representationStatus;
        public string representationLabel;
        public string targetParity;
        public string currentParityTier;
        public int parityScore;
        public string parityScoreLabel;
        public bool fullParityVerified;
        public bool runtimeBacked;
        public bool buildableCard;
        public bool walkableInterior;
        public string shipClass;
        public string cardId;
        public string profileId;
        public string workboardUrl;
        public Phase12ShipParitySystem[] shipSystems = Array.Empty<Phase12ShipParitySystem>();
        public string[] blockingGaps = Array.Empty<string>();
        public string[] nextImplementationSlice = Array.Empty<string>();
        public string[] noGoClaims = Array.Empty<string>();

        public Phase12ShipParitySystem FindSystem(string systemId)
        {
            if (string.IsNullOrWhiteSpace(systemId) || shipSystems == null)
            {
                return null;
            }

            for (var i = 0; i < shipSystems.Length; i++)
            {
                var system = shipSystems[i];
                if (system != null && string.Equals(system.id, systemId, StringComparison.OrdinalIgnoreCase))
                {
                    return system;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class Phase12ShipParitySystem
    {
        public string id;
        public string label;
        public string status;
        public string[] evidence = Array.Empty<string>();
        public string nextStep;
    }

    [DisallowMultipleComponent]
    public sealed class Phase12ShipParityLoader : MonoBehaviour
    {
        public const string ArtifactId = "phase12_all_node_ship_functionality_parity";
        public const string GeneratedParityPath = "Assets/HapaBlackHorizon/Data/Generated/phase12_all_node_ship_functionality_parity.json";

        [SerializeField] private TextAsset parityAsset;
        [SerializeField] private string[] paritySearchPaths =
        {
            GeneratedParityPath
        };

        public Phase12ShipParityDocument CurrentParity { get; private set; }
        public string LoadedParityPath { get; private set; }
        public bool HasParity => CurrentParity?.nodes != null && CurrentParity.nodes.Length > 0;

        public Phase12ShipParityDocument LoadParity(bool required = false)
        {
            string json = null;
            LoadedParityPath = null;

            if (parityAsset != null)
            {
                json = parityAsset.text;
                LoadedParityPath = parityAsset.name;
            }
            else
            {
                json = ReadFirstAvailableParity(out var sourcePath);
                LoadedParityPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentParity = null;
                if (required)
                {
                    throw new FileNotFoundException("No Phase 12 ship parity contract found. Expected " + GeneratedParityPath + ".");
                }

                return null;
            }

            CurrentParity = JsonUtility.FromJson<Phase12ShipParityDocument>(json);
            Normalize(CurrentParity);
            return CurrentParity;
        }

        public Phase12ShipParityNode FindNode(string nodeId)
        {
            if (CurrentParity == null)
            {
                LoadParity();
            }

            return CurrentParity?.FindNode(nodeId);
        }

        private string ReadFirstAvailableParity(out string sourcePath)
        {
            EnsureSearchPaths();

            foreach (var candidate in paritySearchPaths)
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
            if (paritySearchPaths != null && paritySearchPaths.Length > 0)
            {
                return;
            }

            paritySearchPaths = new[]
            {
                GeneratedParityPath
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

        private static void Normalize(Phase12ShipParityDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Phase 12 ship parity JSON could not be parsed.");
            }

            document.summary ??= new Phase12ShipParitySummary();
            document.requiredShipSystems ??= Array.Empty<Phase12RequiredShipSystem>();
            document.safety ??= new Phase12ShipParitySafety();
            document.nodes ??= Array.Empty<Phase12ShipParityNode>();

            for (var i = 0; i < document.requiredShipSystems.Length; i++)
            {
                document.requiredShipSystems[i] ??= new Phase12RequiredShipSystem();
            }

            for (var i = 0; i < document.nodes.Length; i++)
            {
                var node = document.nodes[i] ?? new Phase12ShipParityNode();
                document.nodes[i] = node;
                node.shipSystems ??= Array.Empty<Phase12ShipParitySystem>();
                node.blockingGaps ??= Array.Empty<string>();
                node.nextImplementationSlice ??= Array.Empty<string>();
                node.noGoClaims ??= Array.Empty<string>();

                for (var systemIndex = 0; systemIndex < node.shipSystems.Length; systemIndex++)
                {
                    var system = node.shipSystems[systemIndex] ?? new Phase12ShipParitySystem();
                    node.shipSystems[systemIndex] = system;
                    system.evidence ??= Array.Empty<string>();
                }
            }
        }
    }
}
