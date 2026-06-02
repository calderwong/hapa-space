using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class CrewDutyReplayDocument
    {
        public string schemaVersion;
        public string crewDutyReplayId;
        public string generatedAt;
        public string crewDutyReplayHash;
        public CrewDutyReplaySource source = new CrewDutyReplaySource();
        public CrewDutyReplaySummary summary = new CrewDutyReplaySummary();
        public CrewDutyNode[] nodes = Array.Empty<CrewDutyNode>();

        public CrewDutyNode FindNode(string nodeId)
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
    public sealed class CrewDutyReplaySource
    {
        public string producer;
        public string truthRule;
        public string manifestPath;
        public string runtimeStatePath;
        public string eventLogPath;
        public int eventCount;
    }

    [Serializable]
    public sealed class CrewDutyReplaySummary
    {
        public int nodeCount;
        public int crewSlots;
        public int assignedDuties;
        public int replayEvents;
        public int mappedBoardTasks;
        public bool safeReplayOnly;
        public int identityRecords;
        public int humanIdentityRecords;
        public int avatarIdentityRecords;
        public int agentIdentityRecords;
        public int cronIdentityRecords;
        public int serviceDutyIdentityRecords;
        public int placeholderIdentityRecords;
        public int authorityDisabledRecords;
        public string[] identityKinds = Array.Empty<string>();
    }

    [Serializable]
    public sealed class CrewDutyNode
    {
        public string id;
        public string displayName;
        public string nodeType;
        public string shipClass;
        public int crewCapacity;
        public CrewSlot[] crew = Array.Empty<CrewSlot>();
        public CrewDutyAssignment[] duties = Array.Empty<CrewDutyAssignment>();
        public CrewReplayEvent[] replayEvents = Array.Empty<CrewReplayEvent>();
        public CrewDutySafety safety = new CrewDutySafety();

        public CrewSlot PrimaryCrew()
        {
            if (crew == null)
            {
                return null;
            }

            for (var i = 0; i < crew.Length; i++)
            {
                if (crew[i] != null)
                {
                    return crew[i];
                }
            }

            return null;
        }

        public CrewDutyAssignment PrimaryDuty()
        {
            if (duties == null)
            {
                return null;
            }

            for (var i = 0; i < duties.Length; i++)
            {
                if (duties[i] != null)
                {
                    return duties[i];
                }
            }

            return null;
        }

        public CrewReplayEvent PrimaryReplayEvent()
        {
            if (replayEvents == null)
            {
                return null;
            }

            for (var i = 0; i < replayEvents.Length; i++)
            {
                if (replayEvents[i] != null)
                {
                    return replayEvents[i];
                }
            }

            return null;
        }

        public bool IsSafeReplayOnly =>
            safety != null &&
            !safety.mutationEnabled &&
            string.Equals(safety.commandSafety, "visual_only", StringComparison.OrdinalIgnoreCase);
    }

    [Serializable]
    public sealed class CrewSlot
    {
        public string id;
        public string label;
        public string role;
        public string identityKind;
        public string[] provenanceKinds = Array.Empty<string>();
        public string authorityStatus;
        public CrewIdentityRef identity = new CrewIdentityRef();
        public CrewAvatarRef avatar = new CrewAvatarRef();
        public CrewAuthorityRef authority = new CrewAuthorityRef();
        public string station;
        public string primaryDuty;
        public string[] knowledgeScope = Array.Empty<string>();
        public string source;

        public string DisplayIdentityKind =>
            !string.IsNullOrWhiteSpace(identityKind) ? identityKind :
            !string.IsNullOrWhiteSpace(identity?.kind) ? identity.kind :
            !string.IsNullOrWhiteSpace(avatar?.kind) ? avatar.kind :
            "unknown";

        public string DisplayAuthorityStatus =>
            !string.IsNullOrWhiteSpace(authorityStatus) ? authorityStatus :
            !string.IsNullOrWhiteSpace(authority?.status) ? authority.status :
            "unknown";

        public bool AuthorityDisabled =>
            authority != null &&
            !authority.canExecuteWork &&
            !authority.canMutateRepositories &&
            !authority.canCallServices &&
            !authority.canWriteAssets;
    }

    [Serializable]
    public sealed class CrewIdentityRef
    {
        public string id;
        public string kind;
        public string displayName;
        public string truthStatus;
        public string provenanceSource;
        public string linkedActor;
        public string attribution;
        public string summary;
    }

    [Serializable]
    public sealed class CrewAvatarRef
    {
        public string id;
        public string kind;
        public string truthStatus;
        public string summary;
    }

    [Serializable]
    public sealed class CrewAuthorityRef
    {
        public string status;
        public bool canExecuteWork;
        public bool canMutateRepositories;
        public bool canCallServices;
        public bool canWriteAssets;
        public string permissionSource;
        public string summary;
    }

    [Serializable]
    public sealed class CrewDutyAssignment
    {
        public string id;
        public string dutyId;
        public string label;
        public string assignedCrewId;
        public string assignedCrewLabel;
        public string assignedIdentityKind;
        public string[] assignedProvenanceKinds = Array.Empty<string>();
        public string assignedAuthorityStatus;
        public string room;
        public string status;
        public string truthStatus;
        public string commandSafety;
        public string cadence;
        public string source;
        public string summary;
        public string replaySafety;
    }

    [Serializable]
    public sealed class CrewReplayEvent
    {
        public string id;
        public string kind;
        public string truthStatus;
        public string observedAt;
        public string actor;
        public string actorIdentityKind;
        public string actorAuthorityStatus;
        public string sourceEventId;
        public string taskId;
        public string summary;
        public string replayAction;
        public string replaySafety;
    }

    [Serializable]
    public sealed class CrewDutySafety
    {
        public string commandSafety;
        public bool mutationEnabled;
        public string rule;
    }

    [DisallowMultipleComponent]
    public sealed class CrewDutyReplayLoader : MonoBehaviour
    {
        private const string GeneratedCrewDutyReplayPath = "Assets/HapaBlackHorizon/Data/Generated/crew_duty_replay.json";

        [SerializeField] private TextAsset crewDutyReplayAsset;
        [SerializeField] private string[] crewDutyReplaySearchPaths =
        {
            GeneratedCrewDutyReplayPath
        };

        public CrewDutyReplayDocument CurrentReplay { get; private set; }
        public string LoadedReplayPath { get; private set; }
        public bool HasReplay => CurrentReplay?.nodes != null && CurrentReplay.nodes.Length > 0;
        public int NodeCount => CurrentReplay?.summary?.nodeCount ?? 0;
        public int CrewSlotCount => CurrentReplay?.summary?.crewSlots ?? 0;
        public int AssignedDutyCount => CurrentReplay?.summary?.assignedDuties ?? 0;
        public int ReplayEventCount => CurrentReplay?.summary?.replayEvents ?? 0;
        public int MappedBoardTaskCount => CurrentReplay?.summary?.mappedBoardTasks ?? 0;
        public int IdentityRecordCount => CurrentReplay?.summary?.identityRecords ?? 0;
        public int HumanIdentityRecordCount => CurrentReplay?.summary?.humanIdentityRecords ?? 0;
        public int AvatarIdentityRecordCount => CurrentReplay?.summary?.avatarIdentityRecords ?? 0;
        public int AgentIdentityRecordCount => CurrentReplay?.summary?.agentIdentityRecords ?? 0;
        public int CronIdentityRecordCount => CurrentReplay?.summary?.cronIdentityRecords ?? 0;
        public int ServiceDutyIdentityRecordCount => CurrentReplay?.summary?.serviceDutyIdentityRecords ?? 0;
        public int PlaceholderIdentityRecordCount => CurrentReplay?.summary?.placeholderIdentityRecords ?? 0;
        public int AuthorityDisabledRecordCount => CurrentReplay?.summary?.authorityDisabledRecords ?? 0;
        public bool SafeReplayOnly => CurrentReplay != null && CurrentReplay.summary != null && CurrentReplay.summary.safeReplayOnly && AllNodesSafeReplayOnly(CurrentReplay);

        public CrewDutyReplayDocument LoadReplay(bool required = false)
        {
            string json = null;
            LoadedReplayPath = null;

            if (crewDutyReplayAsset != null)
            {
                json = crewDutyReplayAsset.text;
                LoadedReplayPath = crewDutyReplayAsset.name;
            }
            else
            {
                json = ReadFirstAvailableReplay(out var sourcePath);
                LoadedReplayPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentReplay = null;
                if (required)
                {
                    throw new FileNotFoundException("No crew duty replay document found. Expected generated data at " + GeneratedCrewDutyReplayPath + ".");
                }

                return null;
            }

            CurrentReplay = JsonUtility.FromJson<CrewDutyReplayDocument>(json);
            Normalize(CurrentReplay);
            return CurrentReplay;
        }

        public CrewDutyNode FindNodeReplay(string nodeId)
        {
            return CurrentReplay?.FindNode(nodeId);
        }

        private string ReadFirstAvailableReplay(out string sourcePath)
        {
            EnsureSearchPaths();

            foreach (var candidate in crewDutyReplaySearchPaths)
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
            if (crewDutyReplaySearchPaths != null && crewDutyReplaySearchPaths.Length > 0)
            {
                return;
            }

            crewDutyReplaySearchPaths = new[]
            {
                GeneratedCrewDutyReplayPath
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

        private static void Normalize(CrewDutyReplayDocument document)
        {
            if (document == null)
            {
                throw new InvalidDataException("Crew duty replay JSON could not be parsed.");
            }

            document.source ??= new CrewDutyReplaySource();
            document.summary ??= new CrewDutyReplaySummary();
            document.nodes ??= Array.Empty<CrewDutyNode>();

            var crewSlots = 0;
            var assignedDuties = 0;
            var replayEvents = 0;
            var mappedBoardTasks = 0;
            var identityRecords = 0;
            var humanIdentityRecords = 0;
            var avatarIdentityRecords = 0;
            var agentIdentityRecords = 0;
            var cronIdentityRecords = 0;
            var serviceDutyIdentityRecords = 0;
            var placeholderIdentityRecords = 0;
            var authorityDisabledRecords = 0;
            var safeReplayOnly = true;

            for (var i = 0; i < document.nodes.Length; i++)
            {
                var node = document.nodes[i] ?? new CrewDutyNode();
                document.nodes[i] = node;
                node.crew ??= Array.Empty<CrewSlot>();
                node.duties ??= Array.Empty<CrewDutyAssignment>();
                node.replayEvents ??= Array.Empty<CrewReplayEvent>();
                node.safety ??= new CrewDutySafety();

                for (var crewIndex = 0; crewIndex < node.crew.Length; crewIndex++)
                {
                    var crew = node.crew[crewIndex] ?? new CrewSlot();
                    node.crew[crewIndex] = crew;
                    crew.identity ??= new CrewIdentityRef();
                    crew.avatar ??= new CrewAvatarRef();
                    crew.authority ??= new CrewAuthorityRef();
                    crew.provenanceKinds ??= Array.Empty<string>();
                    crew.knowledgeScope ??= Array.Empty<string>();

                    identityRecords++;
                    if (HasProvenance(crew, "human")) humanIdentityRecords++;
                    if (HasProvenance(crew, "avatar")) avatarIdentityRecords++;
                    if (HasProvenance(crew, "agent")) agentIdentityRecords++;
                    if (HasProvenance(crew, "cron_duty")) cronIdentityRecords++;
                    if (HasProvenance(crew, "service_duty")) serviceDutyIdentityRecords++;
                    if (HasProvenance(crew, "placeholder")) placeholderIdentityRecords++;
                    if (crew.AuthorityDisabled) authorityDisabledRecords++;
                }

                for (var dutyIndex = 0; dutyIndex < node.duties.Length; dutyIndex++)
                {
                    var duty = node.duties[dutyIndex] ?? new CrewDutyAssignment();
                    node.duties[dutyIndex] = duty;
                    duty.assignedProvenanceKinds ??= Array.Empty<string>();
                }

                crewSlots += node.crew.Length;
                assignedDuties += node.duties.Length;
                replayEvents += node.replayEvents.Length;
                safeReplayOnly &= node.IsSafeReplayOnly;

                for (var replayIndex = 0; replayIndex < node.replayEvents.Length; replayIndex++)
                {
                    var replay = node.replayEvents[replayIndex];
                    if (replay != null && !string.IsNullOrWhiteSpace(replay.taskId))
                    {
                        mappedBoardTasks++;
                    }
                }
            }

            document.summary.nodeCount = document.nodes.Length;
            document.summary.crewSlots = crewSlots;
            document.summary.assignedDuties = assignedDuties;
            document.summary.replayEvents = replayEvents;
            document.summary.mappedBoardTasks = mappedBoardTasks;
            document.summary.safeReplayOnly = safeReplayOnly;
            document.summary.identityRecords = identityRecords;
            document.summary.humanIdentityRecords = humanIdentityRecords;
            document.summary.avatarIdentityRecords = avatarIdentityRecords;
            document.summary.agentIdentityRecords = agentIdentityRecords;
            document.summary.cronIdentityRecords = cronIdentityRecords;
            document.summary.serviceDutyIdentityRecords = serviceDutyIdentityRecords;
            document.summary.placeholderIdentityRecords = placeholderIdentityRecords;
            document.summary.authorityDisabledRecords = authorityDisabledRecords;
            document.summary.identityKinds ??= Array.Empty<string>();
        }

        private static bool HasProvenance(CrewSlot crew, string kind)
        {
            if (crew == null || string.IsNullOrWhiteSpace(kind))
            {
                return false;
            }

            if (string.Equals(crew.identityKind, kind, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (crew.provenanceKinds == null)
            {
                return false;
            }

            for (var i = 0; i < crew.provenanceKinds.Length; i++)
            {
                if (string.Equals(crew.provenanceKinds[i], kind, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool AllNodesSafeReplayOnly(CrewDutyReplayDocument document)
        {
            if (document?.nodes == null || document.nodes.Length == 0)
            {
                return false;
            }

            for (var i = 0; i < document.nodes.Length; i++)
            {
                if (document.nodes[i] == null || !document.nodes[i].IsSafeReplayOnly)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
