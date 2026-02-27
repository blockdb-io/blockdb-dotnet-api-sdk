using System.Net;
using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Tests.TestHelpers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BlockDb.Api.Sdk.Tests.Http;

public sealed class RetryHandlerTests
{
    private static BlockDbClientOptions DefaultOptions(Action<BlockDbClientOptions>? configure = null)
    {
        var opts = new BlockDbClientOptions { ClientId = "test", ClientSecret = "secret" };
        configure?.Invoke(opts);
        return opts;
    }

    private static RetryHandler CreateHandler(BlockDbClientOptions options, HttpMessageHandler inner)
    {
        var handler = new RetryHandler(
            Options.Create(options),
            NullLogger<RetryHandler>.Instance);
        handler.InnerHandler = inner;
        return handler;
    }

    private static HttpClient CreateClient(RetryHandler handler)
        => new(handler) { BaseAddress = new Uri("https://api.example.com") };

    [Fact]
    public async Task ReturnsSuccessResponse_WithoutRetrying()
    {
        var fake = FakeHttpMessageHandler.ReturnJson("{}", HttpStatusCode.OK);
        var client = CreateClient(CreateHandler(DefaultOptions(), fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(fake.Requests);
    }

    [Fact]
    public async Task RetriesOnServiceUnavailable_ThenSucceeds()
    {
        var options = DefaultOptions(o =>
        {
            o.MaxRetries = 2;
            o.RetryBaseDelay = TimeSpan.FromMilliseconds(1);
        });

        var fake = FakeHttpMessageHandler.ReturnSequence(
            ("{}", HttpStatusCode.ServiceUnavailable),
            ("{}", HttpStatusCode.ServiceUnavailable),
            ("{}", HttpStatusCode.OK));

        var client = CreateClient(CreateHandler(options, fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, fake.Requests.Count);
    }

    [Fact]
    public async Task ExhaustsRetries_AndReturnsLastFailedResponse()
    {
        var options = DefaultOptions(o =>
        {
            o.MaxRetries = 2;
            o.RetryBaseDelay = TimeSpan.FromMilliseconds(1);
        });

        var fake = FakeHttpMessageHandler.ReturnSequence(
            ("{}", HttpStatusCode.InternalServerError),
            ("{}", HttpStatusCode.InternalServerError),
            ("{}", HttpStatusCode.InternalServerError));

        var client = CreateClient(CreateHandler(options, fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(3, fake.Requests.Count);
    }

    [Fact]
    public async Task DoesNotRetry_OnClientError()
    {
        var fake = FakeHttpMessageHandler.ReturnJson("{}", HttpStatusCode.BadRequest);
        var client = CreateClient(CreateHandler(DefaultOptions(), fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Single(fake.Requests);
    }

    [Fact]
    public async Task DoesNotRetry_OnUnauthorized()
    {
        var fake = FakeHttpMessageHandler.ReturnJson("{}", HttpStatusCode.Unauthorized);
        var client = CreateClient(CreateHandler(DefaultOptions(), fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Single(fake.Requests);
    }

    [Fact]
    public async Task DoesNotRetry_WhenRetryDisabled()
    {
        var options = DefaultOptions(o =>
        {
            o.EnableRetry = false;
            o.MaxRetries = 3;
        });

        var fake = FakeHttpMessageHandler.ReturnJson("{}", HttpStatusCode.ServiceUnavailable);
        var client = CreateClient(CreateHandler(options, fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Single(fake.Requests);
    }

    [Fact]
    public async Task Retries_OnHttpRequestException()
    {
        var options = DefaultOptions(o =>
        {
            o.MaxRetries = 2;
            o.RetryBaseDelay = TimeSpan.FromMilliseconds(1);
        });

        int callCount = 0;
        var fake = new FakeHttpMessageHandler(_ =>
        {
            callCount++;
            if (callCount <= 2)
                throw new HttpRequestException("Network error");
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            };
        });

        var client = CreateClient(CreateHandler(options, fake));

        var response = await client.PostAsync("/test", new StringContent("{}"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, callCount);
    }

    [Fact]
    public async Task RespectsRetryAfterHeader_On429()
    {
        var options = DefaultOptions(o =>
        {
            o.MaxRetries = 1;
            o.RetryBaseDelay = TimeSpan.FromSeconds(60);  // long base delay — should be overridden by Retry-After
        });

        var callCount = 0;
        var fake = new FakeHttpMessageHandler(_ =>
        {
            callCount++;
            if (callCount == 1)
            {
                var r = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
                r.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(
                    TimeSpan.FromMilliseconds(1));
                return r;
            }
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };
        });

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var client = CreateClient(CreateHandler(options, fake));
        var response = await client.PostAsync("/test", new StringContent("{}"));
        sw.Stop();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, callCount);
        // The delay should have been ~1 ms (Retry-After), not 60 seconds (base delay)
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(5),
            $"Expected fast completion but took {sw.Elapsed}");
    }
}
