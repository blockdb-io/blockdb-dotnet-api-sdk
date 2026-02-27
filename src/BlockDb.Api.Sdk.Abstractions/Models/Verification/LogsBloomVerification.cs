namespace BlockDb.Api.Sdk.Models.Verification;

public sealed record LogsBloomVerification
{
    public string? ExpectedBloom { get; init; }
    public string? ComputedBloom { get; init; }

    /// <summary><c>true</c> when the provided bloom matches the computed bloom.</summary>
    public bool IsIdentical { get; init; }
}
