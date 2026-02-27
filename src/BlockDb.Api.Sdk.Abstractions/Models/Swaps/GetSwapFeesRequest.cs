using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Swaps;

public sealed record GetSwapFeesRequest : BlockRangeRequest
{
    public int[]? ExchangeIds { get; init; }
    public string[]? PoolUids { get; init; }
    public string[]? PoolAddresses { get; init; }
    public string[]? PoolIds { get; init; }
    public int[]? PoolTypeIds { get; init; }
    public string[]? TokenInAddresses { get; init; }
    public string[]? TokenOutAddresses { get; init; }
    public string[]? FeeTokenAddresses { get; init; }
}
