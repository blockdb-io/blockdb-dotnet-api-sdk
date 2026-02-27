using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Lineage;

public sealed record GetLineageGenesisRequest : PagedChainRequest
{
    /// <summary>The tracing ID of the record to trace back to its genesis.</summary>
    public required string TracingId { get; init; }
}
