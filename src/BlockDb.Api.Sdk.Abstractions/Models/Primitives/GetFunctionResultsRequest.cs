using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record GetFunctionResultsRequest : BlockRangeRequest
{
    /// <summary>Contract addresses to query (up to 256).</summary>
    public string[]? ContractAddresses { get; init; }

    /// <summary>Function signature hashes (4-byte selectors, hex-encoded).</summary>
    public string[]? SignatureHashes { get; init; }
}
