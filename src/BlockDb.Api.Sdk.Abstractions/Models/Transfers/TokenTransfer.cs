using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Transfers;

public sealed record TokenTransfer : TrackedRecordWithParents
{
    public string? Id { get; init; }
    public int ChainId { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int? LogIndex { get; init; }
    public string? TraceAddress { get; init; }
    public string? FromAddress { get; init; }
    public string? ToAddress { get; init; }

    /// <summary>Token contract address; <c>null</c> for native currency transfers.</summary>
    public string? TokenAddress { get; init; }

    /// <summary>Raw integer amount (no decimal adjustment).</summary>
    public string? AmountRaw { get; init; }

    /// <summary>Decimal-adjusted amount.</summary>
    public string? AmountAdj { get; init; }

    /// <summary>Token ID for ERC-721/1155 transfers.</summary>
    public string? TokenId { get; init; }

    /// <summary>Transfer type: <c>native_tx</c>, <c>native_internal</c>, <c>erc20</c>, <c>erc721</c>, <c>erc1155</c>.</summary>
    public string? TransferType { get; init; }
}
