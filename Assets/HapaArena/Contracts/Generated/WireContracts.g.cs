// GENERATED from schemas/wire-contracts.v1.json. DO NOT EDIT.
using System;
namespace Hapa.Arena.Contracts.Generated {
  [Serializable]
  public sealed class ArenaCardWire {
    public string schemaVersion;
    public string id;
    public string cardType;
    public string sourceCardId;
    public string sourceVersion;
    public string canonStatus;
  }
  [Serializable]
  public sealed class RulesetWire {
    public string schemaVersion;
    public string id;
    public string version;
    public string parameterRegistryId;
    public string numericContractId;
  }
  [Serializable]
  public sealed class OrderWire {
    public string schemaVersion;
    public string matchId;
    public string seatId;
    public string teamId;
    public string orderId;
    public string actorId;
    public string expectedRevision;
    public string orderType;
    public string payloadJson;
  }
  [Serializable]
  public sealed class EventWire {
    public string schemaVersion;
    public string matchId;
    public string sequence;
    public string contentHash;
    public string previousEventHash;
    public string eventHash;
    public string eventType;
    public string payloadJson;
  }
  [Serializable]
  public sealed class SnapshotWire {
    public string schemaVersion;
    public string matchId;
    public string revision;
    public string pulse;
    public string sourceSequence;
    public string sourceEventHash;
    public string stateJson;
    public string stateHash;
  }
  [Serializable]
  public sealed class WhyWire {
    public string schemaVersion;
    public string code;
    public string message;
    public string factsJson;
  }
  [Serializable]
  public sealed class ErrorWire {
    public string schemaVersion;
    public string code;
    public string message;
    public string whyJson;
    public bool retryable;
  }
  [Serializable]
  public sealed class CapabilityWire {
    public string schemaVersion;
    public string node;
    public string version;
    public string contractVersionsJson;
    public string capabilitiesJson;
  }
}
