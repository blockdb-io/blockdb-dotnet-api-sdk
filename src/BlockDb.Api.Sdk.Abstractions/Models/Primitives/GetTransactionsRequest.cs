using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record GetTransactionsRequest : BlockRangeRequest
{
    public long[]? BlockNumbers { get; init; }
    public string[]? TxHashes { get; init; }
    public string[]? FromAddresses { get; init; }
    public string[]? ToAddresses { get; init; }
    public string[]? CreatedContractAddresses { get; init; }

    /// <summary>Filter by transaction success status.</summary>
    public bool? StatusSuccess { get; init; }

    /// <summary>Filter by transaction type (EIP-2718). E.g. 0 = legacy, 2 = EIP-1559.</summary>
    public int[]? TxTypes { get; init; }
}
