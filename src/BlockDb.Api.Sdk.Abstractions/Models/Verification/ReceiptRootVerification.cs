namespace BlockDb.Api.Sdk.Models.Verification;

public sealed record ReceiptRootVerification
{
    public long BlockNumber { get; init; }
    public string? BlockHash { get; init; }
    public string? ParentBlockHash { get; init; }
    public string? ReceiptRoot { get; init; }
    public string? ComputedReceiptRoot { get; init; }

    /// <summary><c>true</c> when the provided receipt root matches the BlockDB-computed root.</summary>
    public bool IsIdentical { get; init; }
}
