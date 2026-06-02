using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class OverwatchEventLogDocument
    {
        public string loadedAt;
        public string sourcePath;
        public OverwatchEventRecord[] events = Array.Empty<OverwatchEventRecord>();

        public OverwatchEventRecord[] FindRecentEventsForNodeOrProject(string nodeId, int maxCount)
        {
            return FindRecentEvents(new OverwatchEventFilter
            {
                nodeId = nodeId,
                maxCount = maxCount,
                includeProjectFallback = true
            });
        }

        public OverwatchEventRecord[] FindRecentEvents(OverwatchEventFilter filter)
        {
            filter ??= new OverwatchEventFilter();
            var limit = Mathf.Max(0, filter.maxCount);
            if (limit == 0 || events == null || events.Length == 0)
            {
                return Array.Empty<OverwatchEventRecord>();
            }

            var matches = new List<OverwatchEventRecord>(limit);
            CollectRecent(matches, limit, filter, true);
            if (matches.Count < limit && filter.includeProjectFallback)
            {
                CollectRecent(matches, limit, filter, false);
            }

            return matches.ToArray();
        }

        public int CountMatchingEvents(OverwatchEventFilter filter)
        {
            filter ??= new OverwatchEventFilter();
            if (events == null || events.Length == 0)
            {
                return 0;
            }

            var count = 0;
            for (var i = 0; i < events.Length; i++)
            {
                if (MatchesFilter(events[i], filter, filter.includeProjectFallback))
                {
                    count++;
                }
            }

            return count;
        }

        public int CountNodeSpecificEvents(string nodeId)
        {
            if (string.IsNullOrWhiteSpace(nodeId) || events == null)
            {
                return 0;
            }

            var count = 0;
            for (var i = 0; i < events.Length; i++)
            {
                if (events[i] != null &&
                    string.Equals(events[i].mappedNodeId, nodeId, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        private void CollectRecent(List<OverwatchEventRecord> matches, int limit, OverwatchEventFilter filter, bool nodeSpecific)
        {
            for (var i = events.Length - 1; i >= 0 && matches.Count < limit; i--)
            {
                var record = events[i];
                if (record == null)
                {
                    continue;
                }

                if (!MatchesFilter(record, filter, !nodeSpecific) || matches.Contains(record))
                {
                    continue;
                }

                matches.Add(record);
            }
        }

        private static bool MatchesFilter(OverwatchEventRecord record, OverwatchEventFilter filter, bool allowProjectFallback)
        {
            if (record == null)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filter?.nodeId))
            {
                var nodeMatches = string.Equals(record.mappedNodeId, filter.nodeId, StringComparison.OrdinalIgnoreCase);
                var projectFallbackMatches = allowProjectFallback && string.IsNullOrWhiteSpace(record.mappedNodeId);
                if (!nodeMatches && !projectFallbackMatches)
                {
                    return false;
                }
            }

            if (!MatchesOptional(filter?.actor, record.actor))
            {
                return false;
            }

            if (!MatchesOptional(filter?.eventType, record.type))
            {
                return false;
            }

            var taskId = !string.IsNullOrWhiteSpace(record.task_id) ? record.task_id : record.payload?.taskId;
            if (!MatchesOptional(filter?.taskId, taskId))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filter?.reviewState) && !RecordMentionsState(record, filter.reviewState))
            {
                return false;
            }

            return true;
        }

        private static bool MatchesOptional(string filterValue, string candidate)
        {
            return string.IsNullOrWhiteSpace(filterValue) ||
                   string.Equals(candidate, filterValue, StringComparison.OrdinalIgnoreCase);
        }

        private static bool RecordMentionsState(OverwatchEventRecord record, string state)
        {
            return string.Equals(record.payload?.from, state, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(record.payload?.to, state, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(record.payload?.truthStatus, state, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(record.protocol?.truthStatus, state, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Serializable]
    public sealed class OverwatchEventFilter
    {
        public string nodeId;
        public string actor;
        public string eventType;
        public string taskId;
        public string reviewState;
        public int maxCount = 6;
        public bool includeProjectFallback = true;

        public bool HasExplicitFilter =>
            !string.IsNullOrWhiteSpace(actor) ||
            !string.IsNullOrWhiteSpace(eventType) ||
            !string.IsNullOrWhiteSpace(taskId) ||
            !string.IsNullOrWhiteSpace(reviewState);
    }

    [Serializable]
    public sealed class OverwatchEventRecord
    {
        public string id;
        public string project_id;
        public string ts;
        public string actor;
        public string type;
        public string task_id;
        public OverwatchEventProtocol protocol = new OverwatchEventProtocol();
        public OverwatchEventLink[] links = Array.Empty<OverwatchEventLink>();
        public OverwatchEventPayload payload = new OverwatchEventPayload();

        [NonSerialized] public string mappedNodeId;
        [NonSerialized] public int sequence;

        public string DisplayTitle()
        {
            if (!string.IsNullOrWhiteSpace(payload?.title))
            {
                return payload.title;
            }

            if (!string.IsNullOrWhiteSpace(payload?.metric))
            {
                return payload.metric;
            }

            if (!string.IsNullOrWhiteSpace(payload?.reason))
            {
                return payload.reason;
            }

            if (!string.IsNullOrWhiteSpace(payload?.body))
            {
                return payload.body;
            }

            return string.IsNullOrWhiteSpace(type) ? "event" : type;
        }
    }

    [Serializable]
    public sealed class OverwatchEventProtocol
    {
        public string truthStatus;
        public string recordOwner;
        public string source;
    }

    [Serializable]
    public sealed class OverwatchEventLink
    {
        public string label;
        public string href;
    }

    [Serializable]
    public sealed class OverwatchEventPayload
    {
        public string taskId;
        public string title;
        public string description;
        public string node;
        public string lane;
        public string body;
        public string scope;
        public string metric;
        public string summary;
        public string reason;
        public string from;
        public string to;
        public string truthStatus;
    }

    [DisallowMultipleComponent]
    public sealed class OverwatchEventLogLoader : MonoBehaviour
    {
        private const string EventLogPathHint =
            "$HAPA_OVERWATCH_KANBAN_ROOT/data/hapa-black-horizon-mvp/events.ndjson";
        private static readonly string LocalEventLogPath =
            Environment.GetEnvironmentVariable("HAPA_BLACK_HORIZON_EVENT_LOG") ?? EventLogPathHint;

        [SerializeField] private TextAsset eventLogAsset;
        [SerializeField] private int maxEventsToLoad = 512;
        [SerializeField] private string[] eventLogSearchPaths =
        {
            LocalEventLogPath
        };

        public OverwatchEventLogDocument CurrentLog { get; private set; }
        public string LoadedEventLogPath { get; private set; }
        public bool HasEvents => CurrentLog?.events != null && CurrentLog.events.Length > 0;

        public OverwatchEventLogDocument LoadEventLog(bool required = false)
        {
            string raw = null;
            LoadedEventLogPath = null;

            if (eventLogAsset != null)
            {
                raw = eventLogAsset.text;
                LoadedEventLogPath = eventLogAsset.name;
            }
            else
            {
                raw = ReadFirstAvailable(out var sourcePath);
                LoadedEventLogPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(raw))
            {
                CurrentLog = null;
                if (required)
                {
                    throw new FileNotFoundException("No Overwatch event log found at " + LocalEventLogPath + ".");
                }

                return null;
            }

            CurrentLog = ParseNdjson(raw, LoadedEventLogPath);
            return CurrentLog;
        }

        public OverwatchEventRecord[] FindRecentEventsForNodeOrProject(string nodeId, int maxCount)
        {
            return CurrentLog?.FindRecentEventsForNodeOrProject(nodeId, maxCount) ?? Array.Empty<OverwatchEventRecord>();
        }

        private string ReadFirstAvailable(out string sourcePath)
        {
            EnsureSearchPaths();
            foreach (var candidate in eventLogSearchPaths)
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

        private OverwatchEventLogDocument ParseNdjson(string raw, string sourcePath)
        {
            var records = new List<OverwatchEventRecord>();
            var taskNodeRefs = new List<TaskNodeRef>();
            var lines = raw.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var start = Mathf.Max(0, lines.Length - Mathf.Max(1, maxEventsToLoad));

            for (var i = start; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                OverwatchEventRecord record;
                try
                {
                    record = JsonUtility.FromJson<OverwatchEventRecord>(line);
                }
                catch (Exception)
                {
                    continue;
                }

                if (record == null)
                {
                    continue;
                }

                Normalize(record, i + 1, taskNodeRefs);
                records.Add(record);
            }

            return new OverwatchEventLogDocument
            {
                loadedAt = DateTime.UtcNow.ToString("O"),
                sourcePath = sourcePath,
                events = records.ToArray()
            };
        }

        private static void Normalize(OverwatchEventRecord record, int sequence, List<TaskNodeRef> taskNodeRefs)
        {
            record.protocol ??= new OverwatchEventProtocol();
            record.payload ??= new OverwatchEventPayload();
            record.links ??= Array.Empty<OverwatchEventLink>();
            record.sequence = sequence;

            var taskId = !string.IsNullOrWhiteSpace(record.task_id) ? record.task_id : record.payload.taskId;
            if (!string.IsNullOrWhiteSpace(record.payload.node) && !string.IsNullOrWhiteSpace(taskId))
            {
                UpsertTaskNode(taskNodeRefs, taskId, record.payload.node);
            }

            if (!string.IsNullOrWhiteSpace(record.payload.node))
            {
                record.mappedNodeId = record.payload.node;
            }
            else if (!string.IsNullOrWhiteSpace(taskId))
            {
                record.mappedNodeId = FindTaskNode(taskNodeRefs, taskId);
            }
        }

        private void EnsureSearchPaths()
        {
            if (eventLogSearchPaths != null && eventLogSearchPaths.Length > 0)
            {
                return;
            }

            eventLogSearchPaths = new[] { LocalEventLogPath };
        }

        private static string ToAbsoluteProjectPath(string assetOrAbsolutePath)
        {
            var expandedPath = ExpandPathHint(assetOrAbsolutePath);
            if (Path.IsPathRooted(expandedPath))
            {
                return expandedPath;
            }

            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            return string.IsNullOrEmpty(projectRoot)
                ? expandedPath
                : Path.Combine(projectRoot, expandedPath);
        }

        private static string ExpandPathHint(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return path;
            }

            const string overwatchRootToken = "$HAPA_OVERWATCH_KANBAN_ROOT";
            if (path.StartsWith(overwatchRootToken, StringComparison.Ordinal))
            {
                var root = Environment.GetEnvironmentVariable("HAPA_OVERWATCH_KANBAN_ROOT");
                if (!string.IsNullOrWhiteSpace(root))
                {
                    return root + path.Substring(overwatchRootToken.Length);
                }
            }

            if (path.StartsWith("~/", StringComparison.Ordinal))
            {
                var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                return string.IsNullOrWhiteSpace(home) ? path : Path.Combine(home, path.Substring(2));
            }

            return path;
        }

        private static void UpsertTaskNode(List<TaskNodeRef> refs, string taskId, string nodeId)
        {
            for (var i = 0; i < refs.Count; i++)
            {
                if (!string.Equals(refs[i].taskId, taskId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                refs[i] = new TaskNodeRef(taskId, nodeId);
                return;
            }

            refs.Add(new TaskNodeRef(taskId, nodeId));
        }

        private static string FindTaskNode(List<TaskNodeRef> refs, string taskId)
        {
            for (var i = refs.Count - 1; i >= 0; i--)
            {
                if (string.Equals(refs[i].taskId, taskId, StringComparison.OrdinalIgnoreCase))
                {
                    return refs[i].nodeId;
                }
            }

            return null;
        }

        private readonly struct TaskNodeRef
        {
            public readonly string taskId;
            public readonly string nodeId;

            public TaskNodeRef(string taskId, string nodeId)
            {
                this.taskId = taskId;
                this.nodeId = nodeId;
            }
        }
    }
}
