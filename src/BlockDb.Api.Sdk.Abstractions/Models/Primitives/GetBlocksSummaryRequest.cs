using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record GetBlocksSummaryRequest : BlockRangeRequest
{
    /// <summary>Include fee histogram in the response. Default: false.</summary>
    public bool? IncludeFeeHistogram { get; init; }

    /// <summary>Time bucket granularity. Values: <c>total</c>, <c>hour</c>, <c>day</c>. Default: <c>total</c>.</summary>
    public string? BucketGranularity { get; init; }
}
