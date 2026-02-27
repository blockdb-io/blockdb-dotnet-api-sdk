using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Verification;

public sealed record VerifyReceiptRootRequest : PagedChainRequest
{
    public required long BlockNumber { get; init; }
    public required string BlockHash { get; init; }
    public required string ReceiptRoot { get; init; }

    /// <summary>Transactions and their receipts to verify against the receipt root.</summary>
    public required IReadOnlyList<ReceiptTransaction> Transactions { get; init; }
}

public sealed record ReceiptTransaction
{
    public required int Index { get; init; }
    public int? Status { get; init; }
    public string? Root { get; init; }
    public required long CumulativeGasUsed { get; init; }
    public required IReadOnlyList<ReceiptLog> Logs { get; init; }
}

public sealed record ReceiptLog
{
    public required string ContractAddress { get; init; }
    public required IReadOnlyList<string> Topics { get; init; }
    public required string Data { get; init; }
}
