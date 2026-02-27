namespace BlockDb.Api.Sdk.Models.Common;

/// <summary>
/// Standard paginated response envelope returned by all list endpoints.
/// </summary>
/// <typeparam name="T">The type of each data item.</typeparam>
public sealed record PagedResponse<T>
{
    /// <summary>Response metadata echoing request parameters and context.</summary>
    public ResponseMeta Meta { get; init; } = new();

    /// <summary>The data items for the current page.</summary>
    public IReadOnlyList<T> Data { get; init; } = Array.Empty<T>();

    /// <summary>
    /// Opaque pagination cursor. Pass this value as <c>Cursor</c> in the next request
    /// to retrieve the following page. <c>null</c> indicates no more pages.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>Number of items in <see cref="Data"/>.</summary>
    public int Count { get; init; }

    /// <summary>Whether more pages are available.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasMorePages => Cursor is not null;
}
