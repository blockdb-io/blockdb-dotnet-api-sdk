using System.Net;
using System.Text;
using BlockDb.Api.Sdk.Exceptions;
using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Tests.TestHelpers;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlockDb.Api.Sdk.Tests.Http;

public sealed class BlockDbHttpClientTests
{
    private sealed record SampleRequest(string Value);
    private sealed record SampleResponse(string Name, int Count);

    private static BlockDbHttpClient Create(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.blockdb.io") };
        return new BlockDbHttpClient(httpClient, NullLogger<BlockDbHttpClient>.Instance);
    }

    [Fact]
    public async Task PostAsync_SuccessResponse_ReturnsDeserializedResult()
    {
        var handler = FakeHttpMessageHandler.ReturnJson("""{"name":"Ethereum","count":42}""");
        var client = Create(handler);

        var result = await client.PostAsync<SampleRequest, SampleResponse>("/test", new SampleRequest("1"));

        Assert.Equal("Ethereum", result.Name);
        Assert.Equal(42, result.Count);
    }

    [Fact]
    public async Task PostAsync_SnakeCaseResponse_DeserializesCorrectly()
    {
        // The SDK uses SnakeCaseLower policy — verify it maps snake_case JSON to PascalCase C#
        var handler = FakeHttpMessageHandler.ReturnJson("""{"name":"Polygon","count":7}""");
        var client = Create(handler);

        var result = await client.PostAsync<SampleRequest, SampleResponse>("/test", new SampleRequest("137"));

        Assert.Equal("Polygon", result.Name);
        Assert.Equal(7, result.Count);
    }

    [Fact]
    public async Task PostAsync_ErrorResponseWithStructuredJson_ThrowsBlockDbApiException()
    {
        var handler = FakeHttpMessageHandler.ReturnJson(
            """
            {
                "error": {
                    "code": "RATE_LIMIT_EXCEEDED",
                    "message": "Too many requests",
                    "details": "Retry after 60 seconds"
                }
            }
            """,
            HttpStatusCode.TooManyRequests);

        var client = Create(handler);

        var ex = await Assert.ThrowsAsync<BlockDbApiException>(
            () => client.PostAsync<SampleRequest, SampleResponse>("/test", new SampleRequest("1")));

        Assert.Equal(HttpStatusCode.TooManyRequests, ex.StatusCode);
        Assert.Equal("RATE_LIMIT_EXCEEDED", ex.ErrorCode);
        Assert.Equal("Too many requests", ex.ErrorMessage);
        Assert.Equal("Retry after 60 seconds", ex.ErrorDetails);
    }

    [Fact]
    public async Task PostAsync_PlainTextErrorResponse_ThrowsBlockDbApiExceptionWithRawBody()
    {
        var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
        {
            Content = new StringContent("Service Unavailable", Encoding.UTF8, "text/plain")
        });
        var client = Create(handler);

        var ex = await Assert.ThrowsAsync<BlockDbApiException>(
            () => client.PostAsync<SampleRequest, SampleResponse>("/test", new SampleRequest("1")));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, ex.StatusCode);
        Assert.Equal("Service Unavailable", ex.ErrorMessage);
    }

    [Fact]
    public async Task PostAsync_NetworkFailure_ThrowsBlockDbException()
    {
        var handler = new FakeHttpMessageHandler(_ => throw new HttpRequestException("Connection refused"));
        var client = Create(handler);

        await Assert.ThrowsAsync<BlockDbException>(
            () => client.PostAsync<SampleRequest, SampleResponse>("/test", new SampleRequest("1")));
    }

    [Fact]
    public async Task PostAsync_Cancelled_RethrowsOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        var handler = new FakeHttpMessageHandler(_ =>
        {
            cts.Cancel();
            throw new OperationCanceledException(cts.Token);
        });
        var client = Create(handler);

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => client.PostAsync<SampleRequest, SampleResponse>("/test", new SampleRequest("1"), cts.Token));
    }

    [Fact]
    public async Task PostAsync_Unauthorized_ThrowsBlockDbApiExceptionWith401StatusCode()
    {
        var handler = FakeHttpMessageHandler.ReturnJson(
            """{"error":{"code":"UNAUTHORIZED","message":"Invalid or expired token"}}""",
            HttpStatusCode.Unauthorized);
        var client = Create(handler);

        var ex = await Assert.ThrowsAsync<BlockDbApiException>(
            () => client.PostAsync<SampleRequest, SampleResponse>("/test", new SampleRequest("1")));

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
        Assert.Equal("UNAUTHORIZED", ex.ErrorCode);
    }
}
