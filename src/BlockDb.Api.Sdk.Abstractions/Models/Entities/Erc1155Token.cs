using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Entities;

public sealed record Erc1155Token : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? ContractAddress { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public string? Name { get; init; }
    public string? Symbol { get; init; }
    public int? Decimals { get; init; }
    public string? Uri { get; init; }
    public bool? SupportsMetadataUri { get; init; }
}
