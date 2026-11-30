using System;
using Hapa.Arena.Contracts.Generated;

namespace Hapa.Arena.Client
{
    [Serializable] public sealed class ArenaGreyboxFixture
    {
        public string schemaVersion;
        public string truthStatus;
        public string projectionAuthority;
        public string matchId;
        public string contentHash;
        public string expectedHeadHash;
        public string expectedFinalStateHash;
        public string sourceReplayHash;
        public EventWire[] events;
        public ArenaGreyboxFrame[] frames;
        public string fixtureHash;
    }

    [Serializable] public sealed class ArenaGreyboxFrame
    {
        public int pulse;
        public int orbit;
        public string stateHash;
        public ArenaGreyboxResources resources;
        public ArenaGreyboxActor[] actors;
        public ArenaGreyboxOrder[] orders;
        public ArenaGreyboxFront[] fronts;
    }

    [Serializable] public sealed class ArenaGreyboxResources { public string compute; public string storage; public string energy; public string bandwidth; }
    [Serializable] public sealed class ArenaGreyboxActor
    {
        public string actorId; public string teamId; public string roleLabel; public string frontId;
        public float x; public float z; public float targetX; public float targetZ;
        public string integrity; public string shipId; public string wingState;
    }
    [Serializable] public sealed class ArenaGreyboxOrder { public string seatId; public string intent; public string sourceSequence; }
    [Serializable] public sealed class ArenaGreyboxContribution { public string avatarControl; public string fleetPressure; public string objectiveControl; public string structureState; public string cardModifier; }
    [Serializable] public sealed class ArenaGreyboxFront { public string frontId; public string teamAScore; public string teamBScore; public string status; public ArenaGreyboxContribution teamA; public ArenaGreyboxContribution teamB; public string winner; public string whyPrimary; public string whyDetail; public string sourceStatus; }
}
