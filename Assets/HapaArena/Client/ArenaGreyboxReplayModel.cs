using System;

namespace Hapa.Arena.Client
{
    public sealed class ArenaGreyboxReplayModel
    {
        private readonly ArenaAuthoritativeEventAdapter adapter = new ArenaAuthoritativeEventAdapter();
        private readonly ArenaEventProjection projection = new ArenaEventProjection();
        private ArenaGreyboxFixture fixture;
        private int eventCursor;
        private int frameCursor;

        public ArenaGreyboxFixture Fixture => fixture;
        public ArenaGreyboxFrame CurrentFrame => fixture?.frames?[frameCursor];
        public int EventCursor => eventCursor;
        public int FrameCursor => frameCursor;
        public string ActualHeadHash => adapter.HeadHash;
        public string ActualStateHash => projection.LastStateHash;
        public bool IsComplete => fixture != null && eventCursor >= fixture.events.Length && frameCursor == fixture.frames.Length - 1;
        public bool FinalAgreement => IsComplete && adapter.HeadHash == fixture.expectedHeadHash && projection.LastStateHash == fixture.expectedFinalStateHash;

        public void Load(ArenaGreyboxFixture value)
        {
            if (value == null || value.schemaVersion != "hapa.arena-unity-greybox-fixture.v1") throw new ArgumentException("GREYBOX_FIXTURE_SCHEMA", nameof(value));
            if (value.events == null || value.events.Length == 0 || value.frames == null || value.frames.Length < 2) throw new ArgumentException("GREYBOX_FIXTURE_EMPTY", nameof(value));
            fixture = value;
            Reset();
        }

        public void Reset()
        {
            if (fixture == null) return;
            adapter.Bind(fixture.matchId, fixture.contentHash);
            projection.Reset();
            eventCursor = 0;
            frameCursor = 0;
            projection.ApplyCheckpoint(fixture.frames[0].stateHash);
        }

        public bool StepPulse()
        {
            if (fixture == null || IsComplete) return false;
            while (eventCursor < fixture.events.Length)
            {
                var arenaEvent = fixture.events[eventCursor++];
                var result = adapter.Apply(arenaEvent);
                if (!result.Applied && !result.Idempotent) throw new InvalidOperationException($"GREYBOX_EVENT_REJECTED:{result.Code}:{result.DivergenceSequence}");
                projection.Apply(arenaEvent);
                if (arenaEvent.eventType != "PULSE_ADVANCED") continue;
                frameCursor = Math.Min(frameCursor + 1, fixture.frames.Length - 1);
                projection.ApplyCheckpoint(fixture.frames[frameCursor].stateHash);
                return true;
            }
            return false;
        }

        public void PlayToEnd()
        {
            while (StepPulse()) { }
        }
    }
}
