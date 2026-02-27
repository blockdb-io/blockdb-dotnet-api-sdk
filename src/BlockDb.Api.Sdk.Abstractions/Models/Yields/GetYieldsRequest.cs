using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Yields;

public sealed record GetYieldsRequest : BlockRangeRequest
{
    public int[]? ExchangeIds { get; init; }
    public string[]? PoolUids { get; init; }
    public string[]? PoolAddresses { get; init; }
    public string[]? PoolIds { get; init; }
    public int[]? PoolTypeIds { get; init; }

    /// <summary>Target holding period in days. Values: 1, 3, 7, 14, 30, 90, 365.</summary>
    public int? TargetPeriodDays { get; init; }

    public string[]? TokenAddresses { get; init; }

    /// <summary>Only return results where the full observation window is covered.</summary>
    public bool? RequireFullPeriod { get; init; }
}
