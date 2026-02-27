using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Entities;

public sealed record GetPoolsRequest : BlockRangeRequest
{
    /// <summary>Filter by pool contract address.</summary>
    public string? Address { get; init; }

    /// <summary>Filter by exchange IDs (e.g. Uniswap V2/V3, Balancer).</summary>
    public int[]? ExchangeIds { get; init; }

    /// <summary>Filter by pool type IDs.</summary>
    public int[]? PoolTypeIds { get; init; }
}
