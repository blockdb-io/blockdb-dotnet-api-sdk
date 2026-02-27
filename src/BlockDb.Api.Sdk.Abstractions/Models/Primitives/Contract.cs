using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record Contract : TrackedRecord
{
    public int ChainId { get; init; }
    public string? ContractId { get; init; }
    public string? ContractAddress { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public string? TraceAddress { get; init; }
    public string? CreatorAddress { get; init; }
    public string? CreationCallType { get; init; }
}
