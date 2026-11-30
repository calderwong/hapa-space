using System;
using System.Collections.Generic;
using Hapa.Arena.Contracts.Generated;

namespace Hapa.Arena.Client
{
    public sealed class ArenaPresentationTimeline
    {
        private readonly Queue<EventWire> pending = new Queue<EventWire>();
        public int PendingCount => pending.Count;
        public float PlaybackSpeed { get; private set; } = 1f;

        public void Enqueue(EventWire arenaEvent)
        {
            if (arenaEvent == null) throw new ArgumentNullException(nameof(arenaEvent));
            pending.Enqueue(arenaEvent);
        }

        public void SetCatchUp(bool enabled) => PlaybackSpeed = enabled ? 4f : 1f;

        public bool TryDequeue(out EventWire arenaEvent)
        {
            if (pending.Count == 0) { arenaEvent = null; return false; }
            arenaEvent = pending.Dequeue();
            return true;
        }

        public void Clear() => pending.Clear();
    }
}
