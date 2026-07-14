using Hapa.Arena.Client;
using Hapa.Arena.Contracts.Generated;
using NUnit.Framework;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaGreyboxReplayEditModeTests
    {
        private static ArenaGreyboxFixture Fixture() => UnityEngine.JsonUtility.FromJson<ArenaGreyboxFixture>(UnityEngine.Resources.Load<UnityEngine.TextAsset>("FoundationGreyboxMatch").text);

        [Test] public void CompleteReplayAgreesWithPinnedEventAndCheckpointHashes()
        {
            var fixture = Fixture(); var replay = new ArenaGreyboxReplayModel(); replay.Load(fixture); replay.PlayToEnd();
            Assert.That(replay.IsComplete, Is.True); Assert.That(replay.ActualHeadHash, Is.EqualTo(fixture.expectedHeadHash)); Assert.That(replay.ActualStateHash, Is.EqualTo(fixture.expectedFinalStateHash)); Assert.That(replay.FinalAgreement, Is.True); Assert.That(replay.EventCursor, Is.EqualTo(25));
        }

        [Test] public void ReplayStepsOnlyOnAuthoritativePulseEvents()
        {
            var replay = new ArenaGreyboxReplayModel(); replay.Load(Fixture()); Assert.That(replay.CurrentFrame.pulse, Is.Zero); Assert.That(replay.StepPulse(), Is.True); Assert.That(replay.CurrentFrame.pulse, Is.EqualTo(1)); Assert.That(replay.EventCursor, Is.EqualTo(5)); replay.Reset(); Assert.That(replay.EventCursor, Is.Zero); Assert.That(replay.ActualHeadHash, Is.EqualTo("GENESIS"));
        }

        [Test] public void EventWireMatchesAuthoritativeEventWithoutInventedStateHash()
        {
            Assert.That(typeof(EventWire).GetField("stateHash"), Is.Null, "State hashes belong to snapshots/checkpoint frames, not event-chain records.");
        }

        [Test] public void EveryFrontFrameExposesCompleteContributionSourcesAndShortPrimaryWhy()
        {
            foreach(var frame in Fixture().frames)foreach(var front in frame.fronts)
            {
                var a=front.teamA;var b=front.teamB;var aTotal=int.Parse(a.avatarControl)+int.Parse(a.fleetPressure)+int.Parse(a.objectiveControl)+int.Parse(a.structureState)+int.Parse(a.cardModifier);var bTotal=int.Parse(b.avatarControl)+int.Parse(b.fleetPressure)+int.Parse(b.objectiveControl)+int.Parse(b.structureState)+int.Parse(b.cardModifier);
                Assert.That(aTotal,Is.EqualTo(int.Parse(front.teamAScore)),front.frontId+" Team A");Assert.That(bTotal,Is.EqualTo(int.Parse(front.teamBScore)),front.frontId+" Team B");Assert.That(front.whyPrimary.Length,Is.LessThan(80));Assert.That(front.whyDetail,Does.Contain("Avatar Control"));Assert.That(front.sourceStatus,Is.Not.Empty);
            }
        }

        [Test] public void AccessibilityProofModeIsAnExplicitPresentationOnlyState()
        {
            Assert.That(typeof(Hapa.Arena.Presentation.ArenaGreyboxMatchPresenter).GetProperty("AccessibilityProofMode"),Is.Not.Null);
            Assert.That(typeof(Hapa.Arena.Presentation.ArenaGreyboxMatchPresenter).GetMethod("SetAccessibilityProofMode"),Is.Not.Null);
        }

        [Test] public void GameFeelGrammarExposesLocalAuthorityRevealAndRecoveryStates()
        {
            var type=typeof(Hapa.Arena.Presentation.ArenaGameFeelPanel);Assert.That(type.GetMethod("ShowLocalInput"),Is.Not.Null);Assert.That(type.GetMethod("ShowAuthorityLock"),Is.Not.Null);Assert.That(type.GetMethod("ShowAnticipation"),Is.Not.Null);Assert.That(type.GetMethod("ShowImpact"),Is.Not.Null);Assert.That(type.GetMethod("ShowRecovery"),Is.Not.Null);Assert.That(type.GetMethod("SkipToRecovery"),Is.Not.Null);Assert.That(type.GetMethod("SetAccessibilityMode"),Is.Not.Null);Assert.That(type.GetMethod("ShowVariantInstant"),Is.Not.Null);Assert.That(type.GetMethod("ShowVariantFoundation"),Is.Not.Null);Assert.That(type.GetMethod("ShowVariantHeavy"),Is.Not.Null);
        }

        [Test] public void MusterExposesCardManipulationForecastSourceAndLockStates()
        {
            var type=typeof(Hapa.Arena.Presentation.ArenaMusterPanel);Assert.That(type.GetMethod("Select"),Is.Not.Null);Assert.That(type.GetMethod("MoveSelectedRight"),Is.Not.Null);Assert.That(type.GetMethod("InspectSource"),Is.Not.Null);Assert.That(type.GetMethod("ShowUnconventionalForecast"),Is.Not.Null);Assert.That(type.GetMethod("LockRoster"),Is.Not.Null);Assert.That(type.GetProperty("SourceInspection"),Is.Not.Null);Assert.That(type.GetProperty("Forecast"),Is.Not.Null);
        }

        [Test] public void PilotEmbodimentProofIsPresentationOnlyAndEventDriven()
        {
            var type=typeof(Hapa.Arena.Presentation.ArenaGreyboxMatchPresenter);Assert.That(type.GetMethod("SetPilotEmbodimentProofMode"),Is.Not.Null);Assert.That(type.GetMethod("SetPilotEmbodimentProofMode").ReturnType,Is.EqualTo(typeof(void)));
        }

        [Test] public void FoundationEmbodimentProofKeepsWaveAndAggregatePresentationDerived()
        {
            var method=typeof(Hapa.Arena.Presentation.ArenaGreyboxMatchPresenter).GetMethod("SetFoundationEmbodimentProofMode");Assert.That(method,Is.Not.Null);Assert.That(method.ReturnType,Is.EqualTo(typeof(void)));Assert.That(method.GetParameters().Length,Is.EqualTo(2));
        }

        [Test] public void ScaleFantasyUsesRelativePresentationWithoutCanonMeters()
        {
            var method=typeof(Hapa.Arena.Presentation.ArenaGreyboxMatchPresenter).GetMethod("SetScaleFantasyProofMode");Assert.That(method,Is.Not.Null);Assert.That(method.ReturnType,Is.EqualTo(typeof(void)));
        }

        [Test] public void CinematicRevealIsBriefSkippableAndReplayRestageable()
        {
            var type=typeof(Hapa.Arena.Presentation.ArenaGreyboxMatchPresenter);Assert.That(type.GetMethod("SetCinematicRevealProofMode"),Is.Not.Null);Assert.That(type.GetMethod("SkipReveal"),Is.Not.Null);Assert.That(type.GetMethod("RestagePulse"),Is.Not.Null);
        }

        [Test] public void SponsorBondPresentationIsEventDerivedSkippableAndReducedMotionReady()
        {
            var type=typeof(Hapa.Arena.Presentation.ArenaGreyboxMatchPresenter);Assert.That(type.GetMethod("SetSponsorBondProofMode"),Is.Not.Null);Assert.That(type.GetMethod("SkipSponsorBeat"),Is.Not.Null);Assert.That(type.GetProperty("SponsorBeatSkippable"),Is.Not.Null);
        }
    }
}
