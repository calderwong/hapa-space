using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class BuildRecipePromotionDryRunDocument
    {
        public string schemaVersion;
        public string generatedAt;
        public string dryRunId;
        public string truthStatus;
        public bool safeMode;
        public bool proposalOnly;
        public bool dryRunOnly;
        public bool promotionEnabled;
        public BuildRecipePromotionDryRunSource source = new BuildRecipePromotionDryRunSource();
        public BuildRecipePromotionDryRunSummary summary = new BuildRecipePromotionDryRunSummary();
        public string[] forbiddenWrites = Array.Empty<string>();
        public BuildRecipePromotionDryRunEnvelope[] commandEnvelopes = Array.Empty<BuildRecipePromotionDryRunEnvelope>();
        public string mvpAction;
    }

    [Serializable]
    public sealed class BuildRecipePromotionDryRunSource
    {
        public string producer;
        public string promotionProtocolId;
        public string promotionProtocolGeneratedAt;
        public bool promotionProtocolSafeMode;
        public bool promotionProtocolEnabled;
    }

    [Serializable]
    public sealed class BuildRecipePromotionDryRunSummary
    {
        public int reviewEntries;
        public int commandAttempts;
        public bool missingConfirmationRefused;
        public bool wrongConfirmationRefused;
        public int acceptedDryRuns;
        public int proposedChanges;
        public bool prefabWritesEnabled;
        public bool sceneMutationEnabled;
        public bool repositoryMutationEnabled;
        public bool serviceExecutionEnabled;
        public bool credentialAccessEnabled;
        public bool boardEventProposalReady;
    }

    [Serializable]
    public sealed class BuildRecipePromotionDryRunEnvelope
    {
        public string id;
        public string command;
        public string recipeId;
        public string confirmationPhrase;
        public string expectedConfirmationPhrase;
        public string status;
        public string reason;
        public bool proposalOnly;
        public bool dryRunOnly;
        public bool mutationEnabled;
        public string[] proposedChanges = Array.Empty<string>();
        public BuildRecipePromotionDryRunBoardEvent boardEventTemplate = new BuildRecipePromotionDryRunBoardEvent();
    }

    [Serializable]
    public sealed class BuildRecipePromotionDryRunBoardEvent
    {
        public string type;
        public string actor;
        public string task_id;
        public BuildRecipePromotionDryRunBoardPayload payload = new BuildRecipePromotionDryRunBoardPayload();
    }

    [Serializable]
    public sealed class BuildRecipePromotionDryRunBoardPayload
    {
        public string scope;
        public string truthStatus;
        public string recordOwner;
        public string source;
        public string resultId;
        public string recipeId;
        public string status;
        public string proposedDestination;
        public string[] proposedChanges = Array.Empty<string>();
        public bool mutationEnabled;
        public bool prefabWritesEnabled;
        public bool sceneMutationEnabled;
        public bool repositoryMutationEnabled;
        public bool serviceExecutionEnabled;
        public bool credentialAccessEnabled;
    }

    [DisallowMultipleComponent]
    public sealed class BuildRecipePromotionDryRunLoader : MonoBehaviour
    {
        private const string GeneratedDryRunPath = "Assets/HapaBlackHorizon/Data/Generated/build_recipe_promotion_dry_run.json";

        [SerializeField] private TextAsset dryRunAsset;
        [SerializeField] private string[] dryRunSearchPaths =
        {
            GeneratedDryRunPath
        };

        public BuildRecipePromotionDryRunDocument CurrentDryRun { get; private set; }
        public string LoadedDryRunPath { get; private set; }
        public bool HasDryRun => CurrentDryRun != null && CurrentDryRun.commandEnvelopes != null && CurrentDryRun.commandEnvelopes.Length > 0;
        public bool SafeMode => CurrentDryRun != null && CurrentDryRun.safeMode;
        public bool ProposalOnly => CurrentDryRun != null && CurrentDryRun.proposalOnly;
        public bool DryRunOnly => CurrentDryRun != null && CurrentDryRun.dryRunOnly;
        public bool PromotionDisabled => CurrentDryRun != null && !CurrentDryRun.promotionEnabled;
        public int CommandAttemptCount => CurrentDryRun?.summary?.commandAttempts ?? CurrentDryRun?.commandEnvelopes?.Length ?? 0;
        public int AcceptedDryRunCount => CurrentDryRun?.summary?.acceptedDryRuns ?? CountStatus(CurrentDryRun, "accepted_dry_run_only");
        public int ProposedChangeCount => CurrentDryRun?.summary?.proposedChanges ?? CountProposedChanges(CurrentDryRun);
        public bool MissingConfirmationRefused => CurrentDryRun?.summary?.missingConfirmationRefused ?? CountStatus(CurrentDryRun, "refused_missing_confirmation") > 0;
        public bool WrongConfirmationRefused => CurrentDryRun?.summary?.wrongConfirmationRefused ?? CountStatus(CurrentDryRun, "refused_wrong_confirmation") > 0;
        public bool BoardEventProposalReady => CurrentDryRun?.summary?.boardEventProposalReady ?? HasBoardEventTemplate(CurrentDryRun);
        public bool MutationDisabled =>
            CurrentDryRun != null &&
            CurrentDryRun.summary != null &&
            !CurrentDryRun.summary.prefabWritesEnabled &&
            !CurrentDryRun.summary.sceneMutationEnabled &&
            !CurrentDryRun.summary.repositoryMutationEnabled &&
            !CurrentDryRun.summary.serviceExecutionEnabled &&
            !CurrentDryRun.summary.credentialAccessEnabled &&
            EnvelopesDisableMutation(CurrentDryRun);

        public BuildRecipePromotionDryRunDocument LoadDryRun(bool required = false)
        {
            string json = null;
            LoadedDryRunPath = null;

            if (dryRunAsset != null)
            {
                json = dryRunAsset.text;
                LoadedDryRunPath = dryRunAsset.name;
            }
            else
            {
                json = ReadFirstAvailable(out var sourcePath);
                LoadedDryRunPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentDryRun = null;
                if (required)
                {
                    throw new FileNotFoundException("No build recipe promotion dry-run report found at " + GeneratedDryRunPath + ".");
                }

                return null;
            }

            CurrentDryRun = JsonUtility.FromJson<BuildRecipePromotionDryRunDocument>(json);
            Normalize(CurrentDryRun);
            return CurrentDryRun;
        }

        private string ReadFirstAvailable(out string sourcePath)
        {
            EnsureSearchPaths();
            foreach (var candidate in dryRunSearchPaths)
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
            if (dryRunSearchPaths != null && dryRunSearchPaths.Length > 0)
            {
                return;
            }

            dryRunSearchPaths = new[] { GeneratedDryRunPath };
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

        private static void Normalize(BuildRecipePromotionDryRunDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Build recipe promotion dry-run JSON could not be parsed.");
            }

            document.source ??= new BuildRecipePromotionDryRunSource();
            document.summary ??= new BuildRecipePromotionDryRunSummary();
            document.forbiddenWrites ??= Array.Empty<string>();
            document.commandEnvelopes ??= Array.Empty<BuildRecipePromotionDryRunEnvelope>();

            for (var i = 0; i < document.commandEnvelopes.Length; i++)
            {
                var envelope = document.commandEnvelopes[i] ?? new BuildRecipePromotionDryRunEnvelope();
                document.commandEnvelopes[i] = envelope;
                envelope.proposedChanges ??= Array.Empty<string>();
                envelope.boardEventTemplate ??= new BuildRecipePromotionDryRunBoardEvent();
                envelope.boardEventTemplate.payload ??= new BuildRecipePromotionDryRunBoardPayload();
                envelope.boardEventTemplate.payload.proposedChanges ??= Array.Empty<string>();
            }
        }

        private static int CountStatus(BuildRecipePromotionDryRunDocument document, string status)
        {
            var count = 0;
            var envelopes = document?.commandEnvelopes ?? Array.Empty<BuildRecipePromotionDryRunEnvelope>();
            for (var i = 0; i < envelopes.Length; i++)
            {
                if (string.Equals(envelopes[i]?.status, status, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountProposedChanges(BuildRecipePromotionDryRunDocument document)
        {
            var count = 0;
            var envelopes = document?.commandEnvelopes ?? Array.Empty<BuildRecipePromotionDryRunEnvelope>();
            for (var i = 0; i < envelopes.Length; i++)
            {
                count += envelopes[i]?.proposedChanges?.Length ?? 0;
            }

            return count;
        }

        private static bool HasBoardEventTemplate(BuildRecipePromotionDryRunDocument document)
        {
            var envelopes = document?.commandEnvelopes ?? Array.Empty<BuildRecipePromotionDryRunEnvelope>();
            for (var i = 0; i < envelopes.Length; i++)
            {
                var template = envelopes[i]?.boardEventTemplate;
                if (string.Equals(template?.type, "telemetry", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(template?.payload?.truthStatus, "proposal_only_dry_run", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool EnvelopesDisableMutation(BuildRecipePromotionDryRunDocument document)
        {
            var envelopes = document?.commandEnvelopes ?? Array.Empty<BuildRecipePromotionDryRunEnvelope>();
            if (envelopes.Length == 0)
            {
                return false;
            }

            for (var i = 0; i < envelopes.Length; i++)
            {
                if (envelopes[i] == null ||
                    !envelopes[i].proposalOnly ||
                    !envelopes[i].dryRunOnly ||
                    envelopes[i].mutationEnabled)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
