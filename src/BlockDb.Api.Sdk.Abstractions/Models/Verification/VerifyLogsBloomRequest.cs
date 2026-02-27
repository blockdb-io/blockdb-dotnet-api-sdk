using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Verification;

public sealed record VerifyLogsBloomRequest : PagedChainRequest
{
    public required long BlockNumber { get; init; }

    /// <summary>Expected bloom filter (512 hex characters).</summary>
    public required string ExpectedBloom { get; init; }

    public required IReadOnlyList<BloomLog> Logs { get; init; }
}

public sealed record BloomLog
{
    public required string ContractAddress { get; init; }
    public required IReadOnlyList<string> Topics { get; init; }
}
