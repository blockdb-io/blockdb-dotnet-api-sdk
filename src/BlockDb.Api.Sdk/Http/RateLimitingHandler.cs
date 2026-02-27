using System.Threading.RateLimiting;
using BlockDb.Api.Sdk.Exceptions;
using Microsoft.Extensions.Options;

namespace BlockDb.Api.Sdk.Http;

/// <summary>
/// A <see cref="DelegatingHandler"/> that enforces a client-side token-bucket rate limit
/// on outgoing API requests to prevent exceeding the BlockDB API quota.
/// </summary>
/// <remarks>
/// Configure via <see cref="BlockDbClientOptions.MaxRequestsPerSecond"/>.
/// Disable entirely by setting <see cref="BlockDbClientOptions.EnableRateLimiting"/> to <c>false</c>.
/// This handler is registered as a singleton so the rate limiter state is shared across all requests.
/// </remarks>
internal sealed class RateLimitingHandler : DelegatingHandler
{
    private readonly BlockDbClientOptions _options;
    private readonly TokenBucketRateLimiter _limiter;

    public RateLimitingHandler(IOptions<BlockDbClientOptions> options)
    {
        _options = options.Value;
        _limiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = Math.Max(1, _options.MaxRequestsPerSecond),
            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
            TokensPerPeriod = Math.Max(1, _options.MaxRequestsPerSecond),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = int.MaxValue,
            AutoReplenishment = true,
        });
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!_options.EnableRateLimiting)
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

        using var lease = await _limiter.AcquireAsync(permitCount: 1, cancellationToken).ConfigureAwait(false);

        if (!lease.IsAcquired)
            throw new BlockDbException("The client-side rate limiter rejected the request. " +
                "Reduce throughput or increase MaxRequestsPerSecond.");

        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _limiter.Dispose();
        base.Dispose(disposing);
    }
}
