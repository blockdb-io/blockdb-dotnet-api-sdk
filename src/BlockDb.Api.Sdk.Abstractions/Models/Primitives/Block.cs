using System.Text.Json.Serialization;
using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record Block : TrackedRecord
{
    public long BlockNumber { get; init; }
    public string? BlockHash { get; init; }
    public string? ParentBlockHash { get; init; }
    public string? ReceiptRoot { get; init; }
    public string? Miner { get; init; }
    public string? GasLimit { get; init; }
    public string? ExtraData { get; init; }
    public long? Size { get; init; }
    public DateTimeOffset? TimestampUtc { get; init; }

    [JsonPropertyName("_computed_receipt_root")]
    public string? ComputedReceiptRoot { get; init; }

    [JsonPropertyName("_computed_receipt_timestamp_utc")]
    public DateTimeOffset? ComputedReceiptTimestampUtc { get; init; }
}
