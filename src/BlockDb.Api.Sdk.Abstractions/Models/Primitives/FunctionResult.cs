using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record FunctionResult : TrackedRecord
{
    public int ChainId { get; init; }
    public string? ContractId { get; init; }
    public string? ContractAddress { get; init; }
    public string? SignatureHash { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? TimestampUtc { get; init; }
    public string? CallData { get; init; }
    public string? Result { get; init; }
}
