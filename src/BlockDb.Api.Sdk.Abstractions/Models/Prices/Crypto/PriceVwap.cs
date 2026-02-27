using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

public sealed record PriceVwap : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? PoolUid { get; init; }
    public int ExchangeId { get; init; }
    public int TypeId { get; init; }
    public string? Vwap { get; init; }
    public long TradeCount { get; init; }
    public string? VolumeBase { get; init; }
    public string? VolumeQuote { get; init; }
    public long StartBlock { get; init; }
    public long EndBlock { get; init; }
    public DateTimeOffset? StartTimestamp { get; init; }
    public DateTimeOffset? EndTimestamp { get; init; }
}
