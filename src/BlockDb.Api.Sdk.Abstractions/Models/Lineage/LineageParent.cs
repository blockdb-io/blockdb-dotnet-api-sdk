using System.Text.Json.Serialization;

namespace BlockDb.Api.Sdk.Models.Lineage;

public sealed record LineageParent
{
    public string? Dataset { get; init; }

    [JsonPropertyName("_tracing_id")]
    public string? TracingId { get; init; }

    /// <summary>Depth of this parent relative to the queried tracing ID.</summary>
    public int Depth { get; init; }
}
