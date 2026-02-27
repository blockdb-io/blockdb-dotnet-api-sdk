using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

public sealed record PriceLwap : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? PoolUid { get; init; }
    public int ExchangeId { get; init; }
    public int TypeId { get; init; }
    public string? Lwap { get; init; }
    public int DepthOffsetBps { get; init; }
    public string? LiquidityVolume { get; init; }
    public DateTimeOffset? StartTimestamp { get; init; }
    public DateTimeOffset? EndTimestamp { get; init; }
}
