using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Entities;

public sealed record GetErc20TokensRequest : BlockRangeRequest
{
    /// <summary>Filter by specific contract address.</summary>
    public string? ContractAddress { get; init; }
}
