using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Yields;

public sealed record GetYieldsRangesRequest : BlockRangeRequest
{
    public int[]? ExchangeIds { get; init; }
    public string[]? PoolUids { get; init; }
    public string[]? PoolAddresses { get; init; }
    public int[]? PoolTypeIds { get; init; }

    /// <summary>Target holding period in days. Values: 1, 3, 7, 14, 30, 90, 365.</summary>
    public int? TargetPeriodDays { get; init; }

    /// <summary>Price range in basis points. Values: 0, 100, 500, 1000, 2000.</summary>
    public int? RangeBps { get; init; }

    public string[]? TokenAddresses { get; init; }
    public bool? RequireFullPeriod { get; init; }
}
