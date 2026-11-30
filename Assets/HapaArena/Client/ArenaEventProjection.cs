using System;
using Hapa.Arena.Contracts.Generated;

namespace Hapa.Arena.Client
{
    public interface IArenaEventSource
    {
        event Action<EventWire> EventReceived;
        event Action<WhyWire> WhyReceived;
        void Connect();
        void Disconnect();
    }

    public interface IArenaOrderSink
    {
        void Submit(OrderWire order);
    }

    public sealed class ArenaEventProjection
    {
        public string MatchId { get; private set; } = string.Empty;
        public string LastSequence { get; private set; } = "-1";
        public string LastStateHash { get; private set; } = string.Empty;
        public string LastEventType { get; private set; } = string.Empty;
        public string LastWhyCode { get; private set; } = string.Empty;
        public string LastWhyMessage { get; private set; } = string.Empty;

        public void Apply(EventWire arenaEvent)
        {
            if (arenaEvent == null) throw new ArgumentNullException(nameof(arenaEvent));
            MatchId = arenaEvent.matchId ?? string.Empty;
            LastSequence = arenaEvent.sequence ?? string.Empty;
            LastEventType = arenaEvent.eventType ?? string.Empty;
        }

        public void Apply(WhyWire why)
        {
            if (why == null) throw new ArgumentNullException(nameof(why));
            LastWhyCode = why.code ?? string.Empty;
            LastWhyMessage = why.message ?? string.Empty;
        }

        public void ApplyCheckpoint(string stateHash)
        {
            LastStateHash = stateHash ?? string.Empty;
        }

        public void Reset()
        {
            MatchId = string.Empty;
            LastSequence = "-1";
            LastStateHash = string.Empty;
            LastEventType = string.Empty;
            LastWhyCode = string.Empty;
            LastWhyMessage = string.Empty;
        }
    }
}
