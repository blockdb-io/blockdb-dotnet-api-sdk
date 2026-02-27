using BlockDb.Api.Sdk.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BlockDb.Api.Sdk.Http;

/// <summary>
/// A <see cref="DelegatingHandler"/> that automatically retries transient HTTP failures.
/// </summary>
/// <remarks>
/// Retries on: 429 Too Many Requests, 500 Internal Server Error, 502 Bad Gateway,
/// 503 Service Unavailable, 504 Gateway Timeout, and <see cref="HttpRequestException"/>.
/// <para>
/// Delay strategy: uses the <c>Retry-After</c> response header when present (on 429);
/// otherwise falls back to exponential backoff — <c>RetryBaseDelay × 2^(attempt-1)</c>.
/// </para>
/// Configure via <see cref="BlockDbClientOptions.EnableRetry"/>, <see cref="BlockDbClientOptions.MaxRetries"/>,
/// and <see cref="BlockDbClientOptions.RetryBaseDelay"/>.
/// </remarks>
internal sealed class RetryHandler(
    IOptions<BlockDbClientOptions> options,
    ILogger<RetryHandler> logger) : DelegatingHandler
{
    private static readonly HashSet<System.Net.HttpStatusCode> RetriableStatusCodes =
    [
        System.Net.HttpStatusCode.TooManyRequests,
        System.Net.HttpStatusCode.InternalServerError,
        System.Net.HttpStatusCode.BadGateway,
        System.Net.HttpStatusCode.ServiceUnavailable,
        System.Net.HttpStatusCode.GatewayTimeout,
    ];

    private readonly BlockDbClientOptions _options = options.Value;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!_options.EnableRetry)
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

        HttpResponseMessage? response = null;
        int attempt = 0;

        while (true)
        {
            HttpRequestException? requestException = null;

            try
            {
                response?.Dispose();
                response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

                if (!RetriableStatusCodes.Contains(response.StatusCode))
                    return response;
            }
            catch (HttpRequestException ex) when (attempt < _options.MaxRetries)
            {
                requestException = ex;
            }

            if (attempt >= _options.MaxRetries)
            {
                if (requestException is not null)
                    throw new BlockDbException("The request failed after exhausting all retries.", requestException);

                return response!;
            }

            attempt++;
            var delay = GetDelay(attempt, response);

            logger.LogWarning(
                "BlockDB API request failed (attempt {Attempt}/{MaxRetries}, status {Status}). Retrying after {Delay}.",
                attempt,
                _options.MaxRetries,
                response?.StatusCode.ToString() ?? "network error",
                delay);

            await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
        }
    }

    private TimeSpan GetDelay(int attempt, HttpResponseMessage? response)
    {
        // Honour Retry-After header if present (typically on 429 responses)
        if (response?.Headers.RetryAfter?.Delta is { } retryAfterDelta && retryAfterDelta > TimeSpan.Zero)
            return retryAfterDelta;

        // Exponential backoff: base * 2^(attempt-1)
        var factor = (int)Math.Pow(2, attempt - 1);
        return _options.RetryBaseDelay * factor;
    }
}
