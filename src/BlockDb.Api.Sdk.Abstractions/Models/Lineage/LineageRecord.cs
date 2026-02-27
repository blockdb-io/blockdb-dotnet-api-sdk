using System.Text.Json;
using System.Text.Json.Serialization;

namespace BlockDb.Api.Sdk.Models.Lineage;

public sealed record LineageRecord
{
    public string? Dataset { get; init; }

    /// <summary>The full record as a raw JSON element (schema is dataset-specific).</summary>
    public JsonElement Record { get; init; }
}

/// <summary>Single-record response for the lineage/record endpoint.</summary>
public sealed record LineageRecordResponse
{
    public LineageRecordMeta? Meta { get; init; }
    public LineageRecord? Data { get; init; }
}

public sealed record LineageRecordMeta
{
    public int ChainId { get; init; }
    public string? TracingId { get; init; }
}
