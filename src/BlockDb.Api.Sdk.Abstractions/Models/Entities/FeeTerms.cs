using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Entities;

public sealed record FeeTerms : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? PoolUid { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }

    /// <summary>Total fee in basis points (string to preserve precision).</summary>
    public string? TotalFee { get; init; }
    public string? UserFee { get; init; }
    public string? ProtocolFee { get; init; }
    public string? ExtraFee { get; init; }
}
