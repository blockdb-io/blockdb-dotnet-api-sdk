using System.Net;
using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Tests.TestHelpers;
using Microsoft.Extensions.Options;

namespace BlockDb.Api.Sdk.Tests.Http;

public sealed class RateLimitingHandlerTests
{
    private static BlockDbClientOptions DefaultOptions(Action<BlockDbClientOptions>? configure = null)
    {
        var opts = new BlockDbClientOptions { ClientId = "test", ClientSecret = "secret" };
        configure?.Invoke(opts);
        return opts;
    }

    private static RateLimitingHandler CreateHandler(BlockDbClientOptions options, HttpMessageHandler inner)
    {
        var handler = new RateLimitingHandler(Options.Create(options));
        handler.InnerHandler = inner;
        return handler;
    }

    private static HttpClient CreateClient(RateLimitingHandler handler)
        => new(handler) { BaseAddress = new Uri("https://api.example.com") };

    [Fact]
    public async Task ForwardsRequest_WhenRateLimitingEnabled()
    {
        var fake = FakeHttpMessageHandler.ReturnJson("{}", HttpStatusCode.OK);
        var client = CreateClient(CreateHandler(DefaultOptions(o => o.EnableRateLimiting = true), fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(fake.Requests);
    }

    [Fact]
    public async Task PassThrough_WhenRateLimitingDisabled()
    {
        var fake = FakeHttpMessageHandler.ReturnJson("{}", HttpStatusCode.OK);
        var client = CreateClient(CreateHandler(DefaultOptions(o => o.EnableRateLimiting = false), fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(fake.Requests);
    }

    [Fact]
    public async Task AllowsMultipleRequests_WithinRateLimit()
    {
        var options = DefaultOptions(o =>
        {
            o.EnableRateLimiting = true;
            o.MaxRequestsPerSecond = 10;
        });

        var fake = FakeHttpMessageHandler.ReturnJson("{}", HttpStatusCode.OK);
        var client = CreateClient(CreateHandler(options, fake));

        for (var i = 0; i < 5; i++)
            await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(5, fake.Requests.Count);
    }

    [Fact]
    public async Task AcquiresToken_BeforeForwardingRequest()
    {
        // Verify the request still reaches the inner handler (token was acquired)
        var options = DefaultOptions(o =>
        {
            o.EnableRateLimiting = true;
            o.MaxRequestsPerSecond = 100;
        });

        bool innerHandlerCalled = false;
        var fake = new FakeHttpMessageHandler(_ =>
        {
            innerHandlerCalled = true;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            };
        });

        var client = CreateClient(CreateHandler(options, fake));
        await client.PostAsync("/test", new StringContent("{}"));

        Assert.True(innerHandlerCalled);
    }
}
