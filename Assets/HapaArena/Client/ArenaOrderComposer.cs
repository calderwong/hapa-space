using System;
using System.Text;
using Hapa.Arena.Contracts.Generated;

namespace Hapa.Arena.Client
{
    public sealed class ArenaOrderComposer
    {
        public const int MaximumPayloadBytes = 16384;

        public OrderWire Compose(string matchId, string seatId, string teamId, string orderId, string actorId, long expectedRevision, string orderType, string payloadJson)
        {
            Require(matchId, nameof(matchId));
            Require(seatId, nameof(seatId));
            Require(teamId, nameof(teamId));
            Require(orderId, nameof(orderId));
            Require(actorId, nameof(actorId));
            Require(orderType, nameof(orderType));
            if (expectedRevision < 0) throw new ArgumentOutOfRangeException(nameof(expectedRevision));
            if (string.IsNullOrWhiteSpace(payloadJson) || Encoding.UTF8.GetByteCount(payloadJson) > MaximumPayloadBytes)
                throw new ArgumentException("Order payload must be non-empty and within the pinned byte budget.", nameof(payloadJson));
            var trimmed = payloadJson.TrimStart();
            if (!trimmed.StartsWith("{") && !trimmed.StartsWith("["))
                throw new ArgumentException("Order payload must be a JSON object or array.", nameof(payloadJson));
            return new OrderWire
            {
                schemaVersion = "hapa.arena-order.v1",
                matchId = matchId,
                seatId = seatId,
                teamId = teamId,
                orderId = orderId,
                actorId = actorId,
                expectedRevision = expectedRevision.ToString(System.Globalization.CultureInfo.InvariantCulture),
                orderType = orderType,
                payloadJson = payloadJson
            };
        }

        private static void Require(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException($"{name} is required.", name);
        }
    }
}
