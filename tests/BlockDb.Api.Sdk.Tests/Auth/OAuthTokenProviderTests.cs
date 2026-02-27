using System.Net;
using BlockDb.Api.Sdk.Auth;
using BlockDb.Api.Sdk.Exceptions;
using BlockDb.Api.Sdk.Tests.TestHelpers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BlockDb.Api.Sdk.Tests.Auth;

public sealed class OAuthTokenProviderTests
{
    // ──────────────────────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static IOptions<BlockDbClientOptions> Options(int bufferSeconds = 60) =>
        Microsoft.Extensions.Options.Options.Create(new BlockDbClientOptions
        {
            ClientId = "test-client",
            ClientSecret = "test-secret",
            TokenRefreshBufferSeconds = bufferSeconds
        });

    /// <summary>
    /// Setting bufferSeconds > expiresIn ensures every call sees the token as expired,
    /// forcing a fresh acquisition without actually waiting.
    /// </summary>
    private static IOptions<BlockDbClientOptions> OptionsAlwaysExpired() => Options(bufferSeconds: 9999);

    private static string TokenJson(
        string accessToken,
        string? refreshToken = null,
        int expiresIn = 900) =>
        $$"""
        {
            "access_token": "{{accessToken}}",
            "refresh_token": {{(refreshToken is null ? "null" : $"\"{refreshToken}\"")}},
            "expires_in": {{expiresIn}},
            "token_type": "Bearer"
        }
        """;

    private static OAuthTokenProvider Build(HttpMessageHandler handler, IOptions<BlockDbClientOptions>? options = null)
    {
        // OAuthTokenProvider posts to a relative URL, so BaseAddress must be set on the HttpClient.
        var factory = new FakeHttpClientFactory(handler, baseAddress: "https://user.blockdb.io");
        return new OAuthTokenProvider(factory, options ?? Options(), NullLogger<OAuthTokenProvider>.Instance);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Tests
    // ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAccessTokenAsync_FirstCall_AcquiresViaClientCredentials()
    {
        var handler = FakeHttpMessageHandler.ReturnJson(TokenJson("tok-abc"));
        await using var provider = Build(handler);

        var token = await provider.GetAccessTokenAsync();

        Assert.Equal("tok-abc", token);
        Assert.Single(handler.Requests);
        Assert.Contains("grant_type=client_credentials", handler.Requests[0].Body);
    }

    [Fact]
    public async Task GetAccessTokenAsync_ValidCachedToken_ReturnsSameTokenWithoutSecondRequest()
    {
        var handler = FakeHttpMessageHandler.ReturnJson(TokenJson("tok-cached", expiresIn: 3600));
        await using var provider = Build(handler, Options(bufferSeconds: 60));

        var first = await provider.GetAccessTokenAsync();
        var second = await provider.GetAccessTokenAsync();

        Assert.Equal("tok-cached", first);
        Assert.Equal("tok-cached", second);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task GetAccessTokenAsync_TokenExpiredDueToBuffer_RefreshesToken()
    {
        // buffer (9999s) > expiresIn (30s) → token looks expired immediately on the second call
        var handler = FakeHttpMessageHandler.ReturnSequence(
            (TokenJson("first-token", expiresIn: 30), HttpStatusCode.OK),
            (TokenJson("second-token", expiresIn: 3600), HttpStatusCode.OK));

        await using var provider = Build(handler, OptionsAlwaysExpired());

        var first = await provider.GetAccessTokenAsync();
        var second = await provider.GetAccessTokenAsync();

        Assert.Equal("first-token", first);
        Assert.Equal("second-token", second);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task GetAccessTokenAsync_WithRefreshToken_UsesRefreshTokenGrant()
    {
        var handler = FakeHttpMessageHandler.ReturnSequence(
            (TokenJson("initial-token", refreshToken: "rt-abc", expiresIn: 30), HttpStatusCode.OK),
            (TokenJson("refreshed-token", expiresIn: 3600), HttpStatusCode.OK));

        await using var provider = Build(handler, OptionsAlwaysExpired());

        await provider.GetAccessTokenAsync();
        var refreshed = await provider.GetAccessTokenAsync();

        Assert.Equal("refreshed-token", refreshed);

        Assert.Contains("grant_type=refresh_token", handler.Requests[1].Body);
        Assert.Contains("refresh_token=rt-abc", handler.Requests[1].Body);
    }

    [Fact]
    public async Task GetAccessTokenAsync_RefreshGrantFails_FallsBackToClientCredentials()
    {
        var handler = FakeHttpMessageHandler.ReturnSequence(
            (TokenJson("initial-token", refreshToken: "rt-expired", expiresIn: 30), HttpStatusCode.OK),
            ("""{"error":"invalid_grant","error_description":"Refresh token expired"}""", HttpStatusCode.BadRequest),
            (TokenJson("fallback-token", expiresIn: 3600), HttpStatusCode.OK));

        await using var provider = Build(handler, OptionsAlwaysExpired());

        await provider.GetAccessTokenAsync();
        var final = await provider.GetAccessTokenAsync();

        Assert.Equal("fallback-token", final);
        Assert.Equal(3, handler.Requests.Count);

        Assert.Contains("grant_type=client_credentials", handler.Requests[2].Body);
    }

    [Fact]
    public async Task GetAccessTokenAsync_HttpError_ThrowsBlockDbAuthException()
    {
        var handler = FakeHttpMessageHandler.ReturnJson(
            """{"error":"unauthorized","error_description":"Invalid client credentials"}""",
            HttpStatusCode.Unauthorized);

        await using var provider = Build(handler);

        await Assert.ThrowsAsync<BlockDbAuthException>(
            () => provider.GetAccessTokenAsync());
    }

    [Fact]
    public async Task GetAccessTokenAsync_EmptyAccessTokenInResponse_ThrowsBlockDbAuthException()
    {
        var handler = FakeHttpMessageHandler.ReturnJson(
            """{"access_token":"","expires_in":900,"token_type":"Bearer"}""");

        await using var provider = Build(handler);

        await Assert.ThrowsAsync<BlockDbAuthException>(
            () => provider.GetAccessTokenAsync());
    }

    [Fact]
    public async Task GetAccessTokenAsync_ForceRefresh_EvictsCachedTokenAndAcquiresNew()
    {
        var handler = FakeHttpMessageHandler.ReturnSequence(
            (TokenJson("first-token", expiresIn: 3600), HttpStatusCode.OK),
            (TokenJson("evicted-fresh-token", expiresIn: 3600), HttpStatusCode.OK));

        await using var provider = Build(handler);

        var first = await provider.GetAccessTokenAsync();
        var evicted = await provider.GetAccessTokenAsync(forceRefresh: true);

        Assert.Equal("first-token", first);
        Assert.Equal("evicted-fresh-token", evicted);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task GetAccessTokenAsync_SetsBasicAuthHeader_OnTokenRequest()
    {
        var handler = FakeHttpMessageHandler.ReturnJson(TokenJson("tok"));
        await using var provider = Build(handler);

        await provider.GetAccessTokenAsync();

        var authHeader = handler.Requests[0].Message.Headers.Authorization;
        Assert.Equal("Basic", authHeader?.Scheme);
        Assert.NotNull(authHeader?.Parameter);
    }
}
