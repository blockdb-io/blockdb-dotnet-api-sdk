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
using Microsoft.Extensions.Options;

namespace BlockDb.Api.Sdk;

/// <summary>
/// Extension methods for registering the BlockDB SDK with Microsoft's dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the BlockDB SDK services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Delegate to configure <see cref="BlockDbClientOptions"/>.</param>
    /// <param name="configureApiHttpClient">
    /// Optional delegate to further configure the API <see cref="IHttpClientBuilder"/>
    /// (e.g. to inject a custom <see cref="System.Net.Http.HttpMessageHandler"/> for testing).
    /// </param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddBlockDbClient(
        this IServiceCollection services,
        Action<BlockDbClientOptions> configure,
        Action<IHttpClientBuilder>? configureApiHttpClient = null)
    {
        services.Configure(configure);

        // Named HttpClient for the data API.
        // Pipeline (outermost → innermost):
        //   AuthenticatingHandler → RetryHandler → RateLimitingHandler → HttpClientHandler
        var apiBuilder = services
            .AddHttpClient(BlockDbHttpClientNames.Api, (sp, client) =>
            {
                var opts = sp.GetRequiredService<IOptions<BlockDbClientOptions>>().Value;
                client.BaseAddress = new Uri(opts.ApiBaseUrl);
                client.Timeout = opts.HttpTimeout;
            })
            .AddHttpMessageHandler<AuthenticatingHandler>()
            .AddHttpMessageHandler<RetryHandler>()
            .AddHttpMessageHandler<RateLimitingHandler>();

        configureApiHttpClient?.Invoke(apiBuilder);

        // Named HttpClient for the auth service — no auth handler (it IS the auth client)
        services.AddHttpClient(BlockDbHttpClientNames.Auth, (sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<BlockDbClientOptions>>().Value;
            client.BaseAddress = new Uri(opts.AuthBaseUrl);
        });

        // Auth
        services.AddTransient<AuthenticatingHandler>();
        services.AddSingleton<ITokenProvider, OAuthTokenProvider>();

        // HTTP pipeline handlers
        services.AddTransient<RetryHandler>();
        services.AddSingleton<RateLimitingHandler>();   // singleton — shared rate-limiter state

        // HTTP client wrapper
        services.AddTransient<BlockDbHttpClient>(sp =>
        {
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<BlockDbHttpClient>>();
            var http = factory.CreateClient(BlockDbHttpClientNames.Api);
            return new BlockDbHttpClient(http, logger);
        });

        // Sub-clients
        services.AddTransient<IPrimitivesClient, PrimitivesClient>();
        services.AddTransient<IEntitiesClient, EntitiesClient>();
        services.AddTransient<ITransfersClient, TransfersClient>();
        services.AddTransient<ISwapsClient, SwapsClient>();
        services.AddTransient<ICryptoPricesClient, CryptoPricesClient>();
        services.AddTransient<IFiatPricesClient, FiatPricesClient>();
        services.AddTransient<IPricesClient, PricesClient>();
        services.AddTransient<ITvlClient, TvlClient>();
        services.AddTransient<IReservesClient, ReservesClient>();
        services.AddTransient<IYieldsClient, YieldsClient>();
        services.AddTransient<ILineageClient, LineageClient>();
        services.AddTransient<IVerificationClient, VerificationClient>();

        // Top-level client — registered as both concrete and interface
        services.AddTransient<BlockDbClient>();
        services.AddTransient<IBlockDbClient, BlockDbClient>();

        return services;
    }
}
