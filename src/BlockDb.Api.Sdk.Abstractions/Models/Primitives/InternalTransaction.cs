using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record InternalTransaction : TrackedRecord
{
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public string? TraceAddress { get; init; }
    public string? CallType { get; init; }
    public string? FromAddress { get; init; }
    public string? ToAddress { get; init; }

    /// <summary>Value transferred in wei (string to preserve precision).</summary>
    public string? ValueWei { get; init; }
    public string? Gas { get; init; }
    public string? GasUsed { get; init; }
    public string? Input { get; init; }
    public string? Output { get; init; }
    public string? Error { get; init; }
    public bool TxSuccess { get; init; }
}
