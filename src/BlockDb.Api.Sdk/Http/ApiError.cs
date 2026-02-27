namespace BlockDb.Api.Sdk.Http;

/// <summary>Structured error payload returned by the BlockDB API.</summary>
internal sealed record ApiError
{
    public ErrorDetail? Error { get; init; }
}

internal sealed record ErrorDetail
{
    public string? Code { get; init; }
    public string? Message { get; init; }
    public string? Details { get; init; }
}
