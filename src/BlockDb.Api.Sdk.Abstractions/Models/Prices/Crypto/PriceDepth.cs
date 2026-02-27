using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

public sealed record PriceDepth : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? PoolUid { get; init; }
    public int ExchangeId { get; init; }
    public int TypeId { get; init; }
    public string? CurrentPrice { get; init; }
    public string? SizeIn { get; init; }
    public string? SizeOut { get; init; }
    public string? TargetPrice { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }
}
