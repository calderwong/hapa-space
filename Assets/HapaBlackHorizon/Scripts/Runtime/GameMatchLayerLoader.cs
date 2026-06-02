using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class GameMatchLayerDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public string matchLayerId;
        public string truthStatus;
        public bool safeMode;
        public bool canonMutationEnabled;
        public string matchMutationScope;
        public GameMatchLayerSource source = new GameMatchLayerSource();
        public GameMatchLayerSummary summary = new GameMatchLayerSummary();
        public GameMatchBoundary[] boundaries = Array.Empty<GameMatchBoundary>();
        public GameMatchResource[] resources = Array.Empty<GameMatchResource>();
        public GameMatchRule[] rules = Array.Empty<GameMatchRule>();
        public GameMatchProposal[] proposalQueue = Array.Empty<GameMatchProposal>();
        public string mvpAction;
    }

    [Serializable]
    public sealed class GameMatchLayerSource
    {
        public string producer;
        public string manifestHash;
        public string promotionProtocolId;
        public int orbitClockEventCount;
        public int overwatchEventCount;
        public string truthStatus;
    }

    [Serializable]
    public sealed class GameMatchLayerSummary
    {
        public int canonNodeCount;
        public int resourceCount;
        public int ruleCount;
        public int proposalCount;
        public int proposalTaskTemplates;
        public bool directUnityMutationEnabled;
        public bool directRepositoryMutationEnabled;
        public bool directServiceExecutionEnabled;
    }

    [Serializable]
    public sealed class GameMatchBoundary
    {
        public string id;
        public string label;
        public string scope;
        public string persistence;
        public string[] allowedReads = Array.Empty<string>();
        public string[] allowedWrites = Array.Empty<string>();
        public string[] forbiddenWrites = Array.Empty<string>();
        public string promotionRule;
    }

    [Serializable]
    public sealed class GameMatchResource
    {
        public string id;
        public string label;
        public string[] derivedFrom = Array.Empty<string>();
        public string matchUse;
        public string displayHint;
    }

    [Serializable]
    public sealed class GameMatchRule
    {
        public string id;
        public string label;
        public string kind;
        public string summary;
        public string[] requiredInputs = Array.Empty<string>();
        public string[] outputs = Array.Empty<string>();
        public string safety;
    }

    [Serializable]
    public sealed class GameMatchProposal
    {
        public string id;
        public string kind;
        public string title;
        public string[] sourceNodeIds = Array.Empty<string>();
        public string[] sourceCards = Array.Empty<string>();
        public GameMatchResourceCosts resourceCosts = new GameMatchResourceCosts();
        public string artifactEffect;
        public string promotionPath;
        public GameMatchBoardTaskTemplate boardTaskTemplate = new GameMatchBoardTaskTemplate();
    }

    [Serializable]
    public sealed class GameMatchResourceCosts
    {
        public int compute;
        public int storage;
        public int time;
        public int love;
        public int truth;
        public int conviction;
    }

    [Serializable]
    public sealed class GameMatchBoardTaskTemplate
    {
        public string type;
        public string actor;
        public string task_id;
        public GameMatchBoardTaskPayload payload = new GameMatchBoardTaskPayload();
    }

    [Serializable]
    public sealed class GameMatchBoardTaskPayload
    {
        public string taskId;
        public string title;
        public string description;
        public string column;
        public string owner;
        public string priority;
        public string node;
        public string lane;
        public string[] tags = Array.Empty<string>();
        public string[] acceptance = Array.Empty<string>();
        public string truthStatus;
        public string recordOwner;
        public string source;
    }

    [DisallowMultipleComponent]
    public sealed class GameMatchLayerLoader : MonoBehaviour
    {
        private const string GeneratedGameMatchLayerPath = "Assets/HapaBlackHorizon/Data/Generated/game_match_layer.json";

        private static readonly string[] RequiredResourceIds =
        {
            "compute",
            "storage",
            "time",
            "love",
            "truth",
            "conviction"
        };

        [SerializeField] private TextAsset gameMatchLayerAsset;
        [SerializeField] private string[] gameMatchLayerSearchPaths =
        {
            GeneratedGameMatchLayerPath
        };

        public GameMatchLayerDocument CurrentLayer { get; private set; }
        public string LoadedLayerPath { get; private set; }
        public bool HasLayer => CurrentLayer != null && CurrentLayer.summary != null;
        public bool SafeMode => CurrentLayer != null && CurrentLayer.safeMode;
        public bool CanonMutationDisabled => CurrentLayer != null && !CurrentLayer.canonMutationEnabled;
        public bool DirectMutationDisabled =>
            CurrentLayer != null &&
            CurrentLayer.summary != null &&
            !CurrentLayer.summary.directUnityMutationEnabled &&
            !CurrentLayer.summary.directRepositoryMutationEnabled &&
            !CurrentLayer.summary.directServiceExecutionEnabled;
        public int ResourceCount => CurrentLayer?.summary?.resourceCount ?? CurrentLayer?.resources?.Length ?? 0;
        public int RuleCount => CurrentLayer?.summary?.ruleCount ?? CurrentLayer?.rules?.Length ?? 0;
        public int ProposalCount => CurrentLayer?.summary?.proposalCount ?? CurrentLayer?.proposalQueue?.Length ?? 0;
        public int ProposalTaskTemplateCount => CurrentLayer?.summary?.proposalTaskTemplates ?? CountProposalTaskTemplates(CurrentLayer);
        public bool RequiredResourcesPresent => HasRequiredResources(CurrentLayer);
        public bool ProposalCostsComplete => CostsComplete(CurrentLayer);
        public bool PromotionPathReferencesProtocol => ReferencesPromotionProtocol(CurrentLayer);

        public GameMatchLayerDocument LoadLayer(bool required = false)
        {
            string json = null;
            LoadedLayerPath = null;

            if (gameMatchLayerAsset != null)
            {
                json = gameMatchLayerAsset.text;
                LoadedLayerPath = gameMatchLayerAsset.name;
            }
            else
            {
                json = ReadFirstAvailable(out var sourcePath);
                LoadedLayerPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentLayer = null;
                if (required)
                {
                    throw new FileNotFoundException("No game match layer found at " + GeneratedGameMatchLayerPath + ".");
                }

                return null;
            }

            CurrentLayer = JsonUtility.FromJson<GameMatchLayerDocument>(json);
            Normalize(CurrentLayer);
            return CurrentLayer;
        }

        private string ReadFirstAvailable(out string sourcePath)
        {
            EnsureSearchPaths();
            foreach (var candidate in gameMatchLayerSearchPaths)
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
            if (gameMatchLayerSearchPaths != null && gameMatchLayerSearchPaths.Length > 0)
            {
                return;
            }

            gameMatchLayerSearchPaths = new[] { GeneratedGameMatchLayerPath };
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

        private static void Normalize(GameMatchLayerDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Game match layer JSON could not be parsed.");
            }

            document.source ??= new GameMatchLayerSource();
            document.summary ??= new GameMatchLayerSummary();
            document.boundaries ??= Array.Empty<GameMatchBoundary>();
            document.resources ??= Array.Empty<GameMatchResource>();
            document.rules ??= Array.Empty<GameMatchRule>();
            document.proposalQueue ??= Array.Empty<GameMatchProposal>();

            for (var i = 0; i < document.boundaries.Length; i++)
            {
                var boundary = document.boundaries[i] ?? new GameMatchBoundary();
                document.boundaries[i] = boundary;
                boundary.allowedReads ??= Array.Empty<string>();
                boundary.allowedWrites ??= Array.Empty<string>();
                boundary.forbiddenWrites ??= Array.Empty<string>();
            }

            for (var i = 0; i < document.resources.Length; i++)
            {
                var resource = document.resources[i] ?? new GameMatchResource();
                document.resources[i] = resource;
                resource.derivedFrom ??= Array.Empty<string>();
            }

            for (var i = 0; i < document.rules.Length; i++)
            {
                var rule = document.rules[i] ?? new GameMatchRule();
                document.rules[i] = rule;
                rule.requiredInputs ??= Array.Empty<string>();
                rule.outputs ??= Array.Empty<string>();
            }

            for (var i = 0; i < document.proposalQueue.Length; i++)
            {
                var proposal = document.proposalQueue[i] ?? new GameMatchProposal();
                document.proposalQueue[i] = proposal;
                proposal.sourceNodeIds ??= Array.Empty<string>();
                proposal.sourceCards ??= Array.Empty<string>();
                proposal.resourceCosts ??= new GameMatchResourceCosts();
                proposal.boardTaskTemplate ??= new GameMatchBoardTaskTemplate();
                proposal.boardTaskTemplate.payload ??= new GameMatchBoardTaskPayload();
                proposal.boardTaskTemplate.payload.tags ??= Array.Empty<string>();
                proposal.boardTaskTemplate.payload.acceptance ??= Array.Empty<string>();
            }
        }

        private static int CountProposalTaskTemplates(GameMatchLayerDocument document)
        {
            var count = 0;
            var proposals = document?.proposalQueue ?? Array.Empty<GameMatchProposal>();
            for (var i = 0; i < proposals.Length; i++)
            {
                if (string.Equals(proposals[i]?.boardTaskTemplate?.type, "task_created", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        private static bool HasRequiredResources(GameMatchLayerDocument document)
        {
            if (document?.resources == null)
            {
                return false;
            }

            for (var i = 0; i < RequiredResourceIds.Length; i++)
            {
                var found = false;
                for (var j = 0; j < document.resources.Length; j++)
                {
                    if (string.Equals(document.resources[j]?.id, RequiredResourceIds[i], StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool CostsComplete(GameMatchLayerDocument document)
        {
            var proposals = document?.proposalQueue ?? Array.Empty<GameMatchProposal>();
            if (proposals.Length == 0)
            {
                return false;
            }

            for (var i = 0; i < proposals.Length; i++)
            {
                var costs = proposals[i]?.resourceCosts;
                if (costs == null ||
                    costs.compute < 0 ||
                    costs.storage < 0 ||
                    costs.time < 0 ||
                    costs.love < 0 ||
                    costs.truth < 0 ||
                    costs.conviction < 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ReferencesPromotionProtocol(GameMatchLayerDocument document)
        {
            var protocolId = document?.source?.promotionProtocolId;
            if (string.IsNullOrWhiteSpace(protocolId))
            {
                return false;
            }

            var rules = document.rules ?? Array.Empty<GameMatchRule>();
            for (var i = 0; i < rules.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(rules[i]?.summary) &&
                    rules[i].summary.IndexOf(protocolId, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
