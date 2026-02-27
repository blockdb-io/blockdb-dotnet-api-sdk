using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Lineage;

public sealed record GetLineageRecordRequest : ChainRequest
{
    public required string TracingId { get; init; }
}
