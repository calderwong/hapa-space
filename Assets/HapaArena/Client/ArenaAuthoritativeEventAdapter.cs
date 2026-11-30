using System;
using System.Collections.Generic;
using System.Globalization;
using Hapa.Arena.Contracts.Generated;

namespace Hapa.Arena.Client
{
    public enum ArenaRecoveryAction { None, RequestPinnedBundle, RequestSnapshot, RequestEventTail }

    public readonly struct ArenaApplyResult
    {
        public readonly bool Applied;
        public readonly bool Idempotent;
        public readonly string Code;
        public readonly ArenaRecoveryAction Recovery;
        public readonly long DivergenceSequence;

        public ArenaApplyResult(bool applied, bool idempotent, string code, ArenaRecoveryAction recovery, long divergenceSequence)
        {
            Applied = applied;
            Idempotent = idempotent;
            Code = code;
            Recovery = recovery;
            DivergenceSequence = divergenceSequence;
        }
    }

    public sealed class ArenaAuthoritativeEventAdapter
    {
        private readonly Dictionary<long, string> eventHashes = new Dictionary<long, string>();
        private readonly List<EventWire> acceptedEvents = new List<EventWire>();
        private string pinnedContentHash = string.Empty;
        private string matchId = string.Empty;
        private string headHash = "GENESIS";
        private long nextSequence;

        public string MatchId => matchId;
        public string PinnedContentHash => pinnedContentHash;
        public string HeadHash => headHash;
        public long NextSequence => nextSequence;
        public IReadOnlyList<EventWire> AcceptedEvents => acceptedEvents;

        public void Bind(string authoritativeMatchId, string contentHash)
        {
            if (string.IsNullOrWhiteSpace(authoritativeMatchId)) throw new ArgumentException("Match ID is required.", nameof(authoritativeMatchId));
            if (!IsHash(contentHash)) throw new ArgumentException("Pinned content hash must be sha256.", nameof(contentHash));
            matchId = authoritativeMatchId;
            pinnedContentHash = contentHash;
            ResetToGenesis();
        }

        public ArenaApplyResult Apply(EventWire arenaEvent)
        {
            if (arenaEvent == null) throw new ArgumentNullException(nameof(arenaEvent));
            if (arenaEvent.schemaVersion != "hapa.arena-event.v1") return Fail("ARENA_EVENT_SCHEMA_MISMATCH", ArenaRecoveryAction.RequestSnapshot, nextSequence);
            if (arenaEvent.matchId != matchId) return Fail("ARENA_EVENT_MATCH_MISMATCH", ArenaRecoveryAction.RequestSnapshot, nextSequence);
            if (arenaEvent.contentHash != pinnedContentHash) return Fail("ARENA_EVENT_CONTENT_MISMATCH", ArenaRecoveryAction.RequestPinnedBundle, nextSequence);
            if (!TryLong(arenaEvent.sequence, out var sequence) || !IsHash(arenaEvent.eventHash))
                return Fail("ARENA_EVENT_CONTRACT_INVALID", ArenaRecoveryAction.RequestEventTail, nextSequence);
            if (sequence < nextSequence)
            {
                return eventHashes.TryGetValue(sequence, out var known) && known == arenaEvent.eventHash
                    ? new ArenaApplyResult(false, true, "ARENA_EVENT_ALREADY_APPLIED", ArenaRecoveryAction.None, -1)
                    : Fail("ARENA_EVENT_FIRST_DIVERGENCE", ArenaRecoveryAction.RequestSnapshot, sequence);
            }
            if (sequence > nextSequence) return Fail("ARENA_EVENT_GAP", ArenaRecoveryAction.RequestEventTail, nextSequence);
            if (arenaEvent.previousEventHash != headHash) return Fail("ARENA_EVENT_CHAIN_DIVERGENCE", ArenaRecoveryAction.RequestSnapshot, sequence);
            eventHashes.Add(sequence, arenaEvent.eventHash);
            acceptedEvents.Add(Clone(arenaEvent));
            headHash = arenaEvent.eventHash;
            nextSequence++;
            return new ArenaApplyResult(true, false, "ARENA_EVENT_APPLIED", ArenaRecoveryAction.None, -1);
        }

        public ArenaApplyResult Restore(SnapshotWire snapshot)
        {
            if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));
            if (snapshot.schemaVersion != "hapa.arena-snapshot.v1" || snapshot.matchId != matchId || !IsHash(snapshot.stateHash) || !IsHash(snapshot.sourceEventHash))
                return Fail("ARENA_SNAPSHOT_MISMATCH", ArenaRecoveryAction.RequestSnapshot, 0);
            if (!TryLong(snapshot.sourceSequence, out var sourceSequence) || sourceSequence < 0)
                return Fail("ARENA_SNAPSHOT_SEQUENCE_INVALID", ArenaRecoveryAction.RequestSnapshot, 0);
            eventHashes.Clear();
            acceptedEvents.Clear();
            eventHashes[sourceSequence] = snapshot.sourceEventHash;
            headHash = snapshot.sourceEventHash;
            nextSequence = sourceSequence + 1;
            return new ArenaApplyResult(true, false, "ARENA_SNAPSHOT_RESTORED", ArenaRecoveryAction.None, -1);
        }

        public ArenaApplyResult Seek(SnapshotWire checkpoint, IEnumerable<EventWire> eventTail, long targetSequence)
        {
            var restored = Restore(checkpoint);
            if (!restored.Applied) return restored;
            foreach (var arenaEvent in eventTail)
            {
                if (!TryLong(arenaEvent.sequence, out var sequence)) return Fail("ARENA_EVENT_CONTRACT_INVALID", ArenaRecoveryAction.RequestEventTail, nextSequence);
                if (sequence > targetSequence) break;
                var result = Apply(arenaEvent);
                if (!result.Applied && !result.Idempotent) return result;
            }
            return new ArenaApplyResult(true, false, "ARENA_REPLAY_SEEK_COMPLETE", ArenaRecoveryAction.None, -1);
        }

        private void ResetToGenesis()
        {
            eventHashes.Clear();
            acceptedEvents.Clear();
            headHash = "GENESIS";
            nextSequence = 0;
        }

        private static ArenaApplyResult Fail(string code, ArenaRecoveryAction recovery, long sequence) => new ArenaApplyResult(false, false, code, recovery, sequence);
        private static bool TryLong(string value, out long result) => long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out result);
        private static bool IsHash(string value) => !string.IsNullOrWhiteSpace(value) && value.StartsWith("sha256:", StringComparison.Ordinal) && value.Length > 7;
        private static EventWire Clone(EventWire value) => new EventWire { schemaVersion = value.schemaVersion, matchId = value.matchId, sequence = value.sequence, contentHash = value.contentHash, previousEventHash = value.previousEventHash, eventHash = value.eventHash, eventType = value.eventType, payloadJson = value.payloadJson };
    }
}
