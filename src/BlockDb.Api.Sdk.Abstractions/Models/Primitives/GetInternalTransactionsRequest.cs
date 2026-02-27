using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record GetInternalTransactionsRequest : BlockRangeRequest
{
    public long[]? BlockNumbers { get; init; }
    public string[]? TxHashes { get; init; }
    public string? FromAddress { get; init; }
    public string? ToAddress { get; init; }

    /// <summary>Call types to include. Values: <c>CALL</c>, <c>DELEGATECALL</c>, <c>STATICCALL</c>, <c>CREATE</c>, <c>CREATE2</c>.</summary>
    public string[]? CallTypes { get; init; }

    /// <summary>Filter by parent transaction success status.</summary>
    public bool? TxSuccess { get; init; }
}
