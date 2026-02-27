using BlockDb.Api.Sdk.Auth;
using BlockDb.Api.Sdk.Clients.Entities;
using BlockDb.Api.Sdk.Clients.Lineage;
using BlockDb.Api.Sdk.Clients.Prices;
using BlockDb.Api.Sdk.Clients.Prices.Crypto;
using BlockDb.Api.Sdk.Clients.Prices.Fiat;
using BlockDb.Api.Sdk.Clients.Primitives;
using BlockDb.Api.Sdk.Clients.Reserves;
using BlockDb.Api.Sdk.Clients.Swaps;
using BlockDb.Api.Sdk.Clients.Transfers;
using BlockDb.Api.Sdk.Clients.Tvl;
using BlockDb.Api.Sdk.Clients.Verification;
using BlockDb.Api.Sdk.Clients.Yields;
using BlockDb.Api.Sdk.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BlockDb.Api.Sdk;

/// <summary>
/// Provides a <see cref="BlockDbClient"/> without requiring a full DI container.
/// Suitable for console apps, scripts, and unit tests.
/// </summary>
public static class BlockDbClientFactory
{
    /// <summary>
    /// Creates a <see cref="BlockDbClient"/> from the provided options.
    /// The returned client owns its internal HTTP clients; call <see cref="IDisposable.Dispose"/>
    /// on the underlying <see cref="IServiceProvider"/> when done.
    /// </summary>
    public static BlockDbClient Create(
        BlockDbClientOptions options,
        ILoggerFactory? loggerFactory = null,
        HttpMessageHandler? apiHttpMessageHandler = null)
    {
        var services = new ServiceCollection();

        if (loggerFactory is not null)
            services.AddSingleton(loggerFactory);
        else
            services.AddLogging();

        services.AddBlockDbClient(o =>
        {
            o.ClientId = options.ClientId;
            o.ClientSecret = options.ClientSecret;
            o.ApiBaseUrl = options.ApiBaseUrl;
            o.AuthBaseUrl = options.AuthBaseUrl;
            o.Scopes = options.Scopes;
            o.TokenRefreshBufferSeconds = options.TokenRefreshBufferSeconds;
            o.HttpTimeout = options.HttpTimeout;
            o.EnableRateLimiting = options.EnableRateLimiting;
            o.MaxRequestsPerSecond = options.MaxRequestsPerSecond;
            o.EnableRetry = options.EnableRetry;
            o.MaxRetries = options.MaxRetries;
            o.RetryBaseDelay = options.RetryBaseDelay;
        },
        configureApiHttpClient: apiHttpMessageHandler is null
            ? null
            : builder => builder.ConfigurePrimaryHttpMessageHandler(() => apiHttpMessageHandler));

        var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<BlockDbClient>();
    }
}
