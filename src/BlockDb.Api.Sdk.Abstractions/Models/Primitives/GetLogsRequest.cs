using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record GetLogsRequest : BlockRangeRequest
{
    public long[]? BlockNumbers { get; init; }
    public string[]? TxHashes { get; init; }
    public string[]? ContractAddresses { get; init; }

    /// <summary>Filter by topic[0] (event signature hashes).</summary>
    public string[]? TopicZeros { get; init; }
}
