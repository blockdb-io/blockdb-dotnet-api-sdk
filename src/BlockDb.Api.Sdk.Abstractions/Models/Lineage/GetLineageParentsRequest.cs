using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Lineage;

public sealed record GetLineageParentsRequest : PagedChainRequest
{
    public required string TracingId { get; init; }

    /// <summary>Maximum traversal depth. Default: 1.</summary>
    public int? MaxDepth { get; init; }
}
