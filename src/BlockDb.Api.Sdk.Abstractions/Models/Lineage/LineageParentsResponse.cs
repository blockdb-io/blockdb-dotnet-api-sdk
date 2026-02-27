using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Lineage;

/// <summary>Extended paged response for lineage/parents which includes a truncation reason.</summary>
public sealed record LineageParentsResponse
{
    public ResponseMeta? Meta { get; init; }
    public IReadOnlyList<LineageParent> Data { get; init; } = Array.Empty<LineageParent>();
    public string? Cursor { get; init; }
    public int Count { get; init; }
    public string? TruncationReason { get; init; }
}
