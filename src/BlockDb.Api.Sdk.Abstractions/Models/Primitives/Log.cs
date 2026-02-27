using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record Log : TrackedRecord
{
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public string? TxHash { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }
    public string? ContractAddress { get; init; }
    public string? TopicZero { get; init; }

    /// <summary>Indexed topics beyond topic[0].</summary>
    public IReadOnlyList<string>? DataTopics { get; init; }

    /// <summary>Non-indexed log data (ABI-encoded hex).</summary>
    public string? Data { get; init; }
}
