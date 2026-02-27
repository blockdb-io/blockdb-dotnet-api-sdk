using System.Text.Json.Serialization;

namespace BlockDb.Api.Sdk.Models.Common;

/// <summary>
/// Mixin-style record for the standard internal tracing/audit fields
/// present on most BlockDB data records.
/// </summary>
public abstract record TrackedRecord
{
    [JsonPropertyName("_tracing_id")]
    public string? TracingId { get; init; }

    [JsonPropertyName("_created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonPropertyName("_updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }
}

/// <summary>Extends <see cref="TrackedRecord"/> with parent lineage IDs.</summary>
public abstract record TrackedRecordWithParents : TrackedRecord
{
    [JsonPropertyName("_parent_tracing_ids")]
    public IReadOnlyList<string>? ParentTracingIds { get; init; }
}
