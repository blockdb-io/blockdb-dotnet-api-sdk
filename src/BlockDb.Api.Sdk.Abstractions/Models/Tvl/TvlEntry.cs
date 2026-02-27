using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Tvl;

public sealed record TvlEntry : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? Id { get; init; }
    public string? PoolUid { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }

    /// <summary>Token amounts in the pool at this snapshot.</summary>
    public IReadOnlyList<string>? TokenAmounts { get; init; }

    /// <summary>Total value locked in USD.</summary>
    public string? TvlUsd { get; init; }
}
