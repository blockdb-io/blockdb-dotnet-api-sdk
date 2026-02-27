using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record GetContractsRequest : BlockRangeRequest
{
    /// <summary>Filter by specific contract addresses (up to 256).</summary>
    public string[]? ContractAddresses { get; init; }

    public long[]? BlockNumbers { get; init; }
}
