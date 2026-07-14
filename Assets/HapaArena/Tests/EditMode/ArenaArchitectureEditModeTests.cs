using Hapa.Arena.Client;
using Hapa.Arena.Contracts.Generated;
using NUnit.Framework;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaArchitectureEditModeTests
    {
        [Test]
        public void EventAndWhyProjectionPreserveAuthoritativeFacts()
        {
            var projection = new ArenaEventProjection();
            projection.Apply(new EventWire { matchId = "match-1", sequence = "7", eventType = "FRONT_SCORED" });
            projection.ApplyCheckpoint("sha256:state");
            projection.Apply(new WhyWire { code = "FRONT_SCORE", message = "Archive changed the Orbit." });
            Assert.That(projection.MatchId, Is.EqualTo("match-1"));
            Assert.That(projection.LastSequence, Is.EqualTo("7"));
            Assert.That(projection.LastStateHash, Is.EqualTo("sha256:state"));
            Assert.That(projection.LastWhyCode, Is.EqualTo("FRONT_SCORE"));
        }
    }
}
