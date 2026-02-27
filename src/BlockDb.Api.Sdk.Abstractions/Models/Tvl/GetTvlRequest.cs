using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Tvl;

public sealed record GetTvlRequest : BlockRangeRequest
{
    public int[]? ExchangeIds { get; init; }
    public string[]? PoolUids { get; init; }
    public string[]? PoolAddresses { get; init; }
    public int[]? PoolTypeIds { get; init; }

    /// <summary>Minimum TVL in USD to include.</summary>
    public decimal? MinTvlUsd { get; init; }

    /// <summary>Maximum TVL in USD to include.</summary>
    public decimal? MaxTvlUsd { get; init; }
}
