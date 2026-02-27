using System.Net;

namespace BlockDb.Api.Sdk.Exceptions;

/// <summary>
/// Thrown when the BlockDB API returns a non-success HTTP response.
/// Contains structured error information from the response body.
/// </summary>
public sealed class BlockDbApiException(
    HttpStatusCode statusCode,
    string? errorCode,
    string? errorMessage,
    string? errorDetails = null)
    : BlockDbException(BuildMessage(statusCode, errorCode, errorMessage))
{
    /// <summary>HTTP status code returned by the API.</summary>
    public HttpStatusCode StatusCode { get; } = statusCode;

    /// <summary>Machine-readable error code returned by the API (e.g. <c>UNAUTHORIZED</c>, <c>RATE_LIMIT_EXCEEDED</c>).</summary>
    public string? ErrorCode { get; } = errorCode;

    /// <summary>Human-readable error message from the API.</summary>
    public string? ErrorMessage { get; } = errorMessage;

    /// <summary>Optional additional details from the API error payload.</summary>
    public string? ErrorDetails { get; } = errorDetails;

    private static string BuildMessage(HttpStatusCode statusCode, string? code, string? message)
    {
        var parts = new List<string> { $"HTTP {(int)statusCode} {statusCode}" };
        if (!string.IsNullOrEmpty(code)) parts.Add($"[{code}]");
        if (!string.IsNullOrEmpty(message)) parts.Add(message);
        return string.Join(" ", parts);
    }
}
