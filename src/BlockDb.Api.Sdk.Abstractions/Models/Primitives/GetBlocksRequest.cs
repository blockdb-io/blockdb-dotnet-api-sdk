using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record GetBlocksRequest : BlockRangeRequest
{
    /// <summary>Filter by specific block numbers (mutually exclusive with range filters).</summary>
    public long[]? BlockNumbers { get; init; }

    /// <summary>Filter by specific block hashes (mutually exclusive with range filters).</summary>
    public string[]? BlockHashes { get; init; }
}
