using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlockDb.Api.Sdk.Diagnostics;
using BlockDb.Api.Sdk.Exceptions;
using Microsoft.Extensions.Logging;

namespace BlockDb.Api.Sdk.Http;

/// <summary>
/// Wraps an <see cref="HttpClient"/> to provide JSON serialization, error handling,
/// and structured exception mapping for the BlockDB API.
/// </summary>
public sealed class BlockDbHttpClient(HttpClient http, ILogger<BlockDbHttpClient> logger)
{
    internal static readonly JsonSerializerOptions JsonOptions = BuildJsonOptions();

    private static JsonSerializerOptions BuildJsonOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
        };

#if NET10_0_OR_GREATER
        // .NET 10: throw immediately on duplicate JSON property names in responses
        // rather than silently overwriting the earlier value.
        options.AllowDuplicateProperties = false;
#endif

        return options;
    }

    private readonly HttpClient _http = http;
    private readonly ILogger<BlockDbHttpClient> _logger = logger;

    /// <summary>
    /// Sends a POST request to <paramref name="path"/> with the given <paramref name="request"/> body
    /// and deserializes the response as <typeparamref name="TResponse"/>.
    /// </summary>
    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        string path,
        TRequest request,
        CancellationToken cancellationToken = default)
        where TRequest : class
        where TResponse : class
    {
        _logger.LogDebug("POST {Path}", path);

        using var activity = BlockDbActivitySource.Source.StartActivity(
            "blockdb.api.post", ActivityKind.Client);
        activity?.SetTag("http.request.method", "POST");
        activity?.SetTag("url.path", path);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(request, options: JsonOptions)
        };

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Request cancelled.");
            throw;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            throw new BlockDbException($"HTTP request to {path} failed.", ex);
        }

        using (response)
        {
            activity?.SetTag("http.response.status_code", (int)response.StatusCode);

            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("BlockDB API returned {StatusCode} for {Path}. Body: {Body}",
                    (int)response.StatusCode, path, body);

                activity?.SetStatus(ActivityStatusCode.Error,
                    $"API returned {(int)response.StatusCode}");

                ThrowApiException(response.StatusCode, body);
            }

            try
            {
                var result = JsonSerializer.Deserialize<TResponse>(body, JsonOptions);
                if (result is null)
                    throw new BlockDbException($"API response from {path} was empty or could not be deserialized.");
                return result;
            }
            catch (JsonException ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                throw new BlockDbException($"Failed to deserialize response from {path}.", ex);
            }
        }
    }

    private static void ThrowApiException(System.Net.HttpStatusCode statusCode, string body)
    {
        string? code = null, message = null, details = null;

        try
        {
            var error = JsonSerializer.Deserialize<ApiError>(body, JsonOptions);
            code = error?.Error?.Code;
            message = error?.Error?.Message;
            details = error?.Error?.Details;
        }
        catch (JsonException)
        {
            message = body;
        }

        throw new BlockDbApiException(statusCode, code, message, details);
    }
}
