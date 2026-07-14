using System.Linq;
using Hapa.Arena.Client;
using Hapa.Arena.Contracts.Generated;
using NUnit.Framework;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaEventAdapterEditModeTests
    {
        private static EventWire Event(long sequence, string previous, string hash) => new EventWire
        {
            schemaVersion = "hapa.arena-event.v1", matchId = "m", sequence = sequence.ToString(), contentHash = "sha256:content",
            previousEventHash = previous, eventHash = hash, eventType = "PULSE_ADVANCED", payloadJson = "{}"
        };

        [Test]
        public void ComposerCreatesOnlyContractOrderAndRejectsOversize()
        {
            var composer = new ArenaOrderComposer();
            var order = composer.Compose("m", "seat-a", "red", "o", "avatar", 2, "MOVE", "{\"path\":[]}");
            Assert.That(order.schemaVersion, Is.EqualTo("hapa.arena-order.v1"));
            Assert.That(order.expectedRevision, Is.EqualTo("2"));
            Assert.Throws<System.ArgumentException>(() => composer.Compose("m", "s", "t", "o", "a", 0, "MOVE", new string('x', ArenaOrderComposer.MaximumPayloadBytes + 1)));
        }

        [Test]
        public void ApplicationIsIdempotentAndDiagnosesFirstDivergence()
        {
            var adapter = new ArenaAuthoritativeEventAdapter();
            adapter.Bind("m", "sha256:content");
            var first = Event(0, "GENESIS", "sha256:event-0");
            Assert.That(adapter.Apply(first).Applied, Is.True);
            Assert.That(adapter.Apply(first).Idempotent, Is.True);
            var divergent = Event(0, "GENESIS", "sha256:different");
            var result = adapter.Apply(divergent);
            Assert.That(result.Code, Is.EqualTo("ARENA_EVENT_FIRST_DIVERGENCE"));
            Assert.That(result.DivergenceSequence, Is.EqualTo(0));
            Assert.That(result.Recovery, Is.EqualTo(ArenaRecoveryAction.RequestSnapshot));
        }

        [Test]
        public void CursorGapCheckpointRestoreAndSeekAreRecoverable()
        {
            var adapter = new ArenaAuthoritativeEventAdapter();
            adapter.Bind("m", "sha256:content");
            Assert.That(adapter.Apply(Event(2, "sha256:event-1", "sha256:event-2")).Recovery, Is.EqualTo(ArenaRecoveryAction.RequestEventTail));
            var snapshot = new SnapshotWire { schemaVersion = "hapa.arena-snapshot.v1", matchId = "m", revision = "2", pulse = "1", sourceSequence = "1", sourceEventHash = "sha256:event-1", stateJson = "{}", stateHash = "sha256:state-1" };
            var tail = new[] { Event(2, "sha256:event-1", "sha256:event-2"), Event(3, "sha256:event-2", "sha256:event-3") };
            Assert.That(adapter.Seek(snapshot, tail, 2).Applied, Is.True);
            Assert.That(adapter.HeadHash, Is.EqualTo("sha256:event-2"));
            Assert.That(adapter.AcceptedEvents.Select(x => x.sequence), Is.EquivalentTo(new[] { "2" }));
        }

        [Test]
        public void PresentationCatchUpChangesClockButDropsNoEvents()
        {
            var timeline = new ArenaPresentationTimeline();
            timeline.Enqueue(Event(0, "GENESIS", "sha256:event-0"));
            timeline.Enqueue(Event(1, "sha256:event-0", "sha256:event-1"));
            timeline.SetCatchUp(true);
            Assert.That(timeline.PlaybackSpeed, Is.EqualTo(4f));
            Assert.That(timeline.TryDequeue(out var first), Is.True);
            Assert.That(first.sequence, Is.EqualTo("0"));
            Assert.That(timeline.TryDequeue(out var second), Is.True);
            Assert.That(second.sequence, Is.EqualTo("1"));
            Assert.That(timeline.PendingCount, Is.Zero);
        }

        [Test]
        public void ClientAssemblyContainsNoAuthorityVocabulary()
        {
            var methods = typeof(ArenaAuthoritativeEventAdapter).Assembly.GetTypes().SelectMany(type => type.GetMethods()).Select(method => method.Name).ToArray();
            Assert.That(methods, Has.None.Matches<string>(name => name.Contains("ResolveMovement") || name.Contains("ScoreFront") || name.Contains("ChooseBot") || name.Contains("ResolveVictory")));
        }
    }
}
