using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Entities;

public sealed record GetErc1155TokensRequest : BlockRangeRequest
{
    public string? ContractAddress { get; init; }
}
