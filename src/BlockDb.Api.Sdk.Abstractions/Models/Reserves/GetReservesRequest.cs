using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Reserves;

public sealed record GetReservesRequest : BlockRangeRequest
{
    public int[]? ExchangeIds { get; init; }
    public string[]? PoolUids { get; init; }
    public string[]? PoolAddresses { get; init; }
    public string[]? PoolIds { get; init; }
    public int[]? PoolTypeIds { get; init; }
}
