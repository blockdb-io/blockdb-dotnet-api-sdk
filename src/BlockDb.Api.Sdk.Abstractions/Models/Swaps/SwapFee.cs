using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Swaps;

public sealed record SwapFee : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? Id { get; init; }
    public string? PoolUid { get; init; }
    public int ExchangeId { get; init; }
    public int TypeId { get; init; }
    public string? TokenIn { get; init; }
    public string? TokenOut { get; init; }
    public string? FeeToken { get; init; }
    public string? AmountIn { get; init; }
    public string? AmountOut { get; init; }
    public string? FeeAmountTotal { get; init; }
    public string? FeeAmountUser { get; init; }
    public string? FeeAmountProtocol { get; init; }
    public string? FeeAmountExtra { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }
}
