using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

public sealed record PricePrint : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? PoolUid { get; init; }
    public int ExchangeId { get; init; }
    public int TypeId { get; init; }
    public string? TokenIn { get; init; }
    public string? TokenOut { get; init; }
    public string? AmountIn { get; init; }
    public string? AmountOut { get; init; }

    /// <summary>Execution price for this swap.</summary>
    public string? ExecPrice { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }
}
