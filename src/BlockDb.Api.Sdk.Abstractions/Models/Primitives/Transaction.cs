using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record Transaction : TrackedRecord
{
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public string? TxHash { get; init; }
    public int TxIndex { get; init; }
    public string? FromAddress { get; init; }
    public string? ToAddress { get; init; }
    public string? CreatedContractAddress { get; init; }
    public string? GasUsed { get; init; }

    /// <summary>Effective gas price in wei (returned as string to preserve precision).</summary>
    public string? EffectiveGasPriceWei { get; init; }
    public bool StatusSuccess { get; init; }
    public string? Root { get; init; }
    public int? TxType { get; init; }
}
