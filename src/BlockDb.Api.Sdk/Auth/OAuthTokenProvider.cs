using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using BlockDb.Api.Sdk.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BlockDb.Api.Sdk.Auth;

/// <summary>
/// OAuth 2.0 Client Credentials token provider with in-memory caching and automatic refresh.
/// Thread-safe via <see cref="SemaphoreSlim"/>.
/// </summary>
public sealed class OAuthTokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<BlockDbClientOptions> options,
    ILogger<OAuthTokenProvider> logger) : ITokenProvider, IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly BlockDbClientOptions _options = options.Value;
    private readonly ILogger<OAuthTokenProvider> _logger = logger;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    private string? _accessToken;
    private string? _refreshToken;
    private DateTimeOffset _expiresAt = DateTimeOffset.MinValue;

    /// <inheritdoc />
    public async Task<string> GetAccessTokenAsync(bool forceRefresh = false, CancellationToken cancellationToken = default)
    {
        if (!forceRefresh && IsTokenValid())
            return _accessToken!;

        await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!forceRefresh && IsTokenValid())
                return _accessToken!;

            if (forceRefresh)
            {
                _logger.LogDebug("Forced token eviction requested (e.g. after 401). Re-acquiring.");
                _accessToken = null;
            }

            await RefreshOrAcquireAsync(cancellationToken).ConfigureAwait(false);
            return _accessToken!;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private bool IsTokenValid()
    {
        if (_accessToken is null) return false;
        var bufferExpiry = _expiresAt - TimeSpan.FromSeconds(_options.TokenRefreshBufferSeconds);
        return DateTimeOffset.UtcNow < bufferExpiry;
    }

    private async Task RefreshOrAcquireAsync(CancellationToken cancellationToken)
    {
        if (_refreshToken is not null)
        {
            try
            {
                _logger.LogDebug("Attempting OAuth token refresh using refresh_token grant.");
                var refreshed = await PostTokenAsync(
                    BuildRefreshTokenContent(_refreshToken),
                    cancellationToken).ConfigureAwait(false);

                ApplyToken(refreshed);
                _logger.LogDebug("Token refreshed successfully via refresh_token. Expires at {ExpiresAt}.", _expiresAt);
                return;
            }
            catch (BlockDbAuthException ex)
            {
                _logger.LogWarning(ex, "Refresh token grant failed; falling back to client_credentials.");
                _refreshToken = null;
            }
        }

        _logger.LogDebug("Acquiring new token via client_credentials grant.");
        var token = await PostTokenAsync(
            BuildClientCredentialsContent(),
            cancellationToken).ConfigureAwait(false);

        ApplyToken(token);
        _logger.LogDebug("Token acquired via client_credentials. Expires at {ExpiresAt}.", _expiresAt);
    }

    private void ApplyToken(TokenResponse response)
    {
        _accessToken = response.AccessToken;
        _refreshToken = response.RefreshToken ?? _refreshToken;

        var expiresIn = response.ExpiresIn > 0 ? response.ExpiresIn : 900;
        _expiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresIn);
    }

    private async Task<TokenResponse> PostTokenAsync(
        HttpContent content,
        CancellationToken cancellationToken)
    {
        var http = _httpClientFactory.CreateClient(BlockDbHttpClientNames.Auth);
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_options.ClientId}:{_options.ClientSecret}"));

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/authorization/token");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        request.Content = content;

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new BlockDbAuthException("Failed to reach the BlockDB authentication endpoint.", ex);
        }

        using (response)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                throw new BlockDbAuthException(
                    $"Token request failed with HTTP {(int)response.StatusCode}: {body}");

            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(body, JsonOptions);

            if (tokenResponse is null || string.IsNullOrEmpty(tokenResponse.AccessToken))
                throw new BlockDbAuthException("Token response did not contain a valid access_token.");

            return tokenResponse;
        }
    }

    private FormUrlEncodedContent BuildClientCredentialsContent() =>
        new(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["scope"] = _options.Scopes
        });

    private static FormUrlEncodedContent BuildRefreshTokenContent(string refreshToken) =>
        new(new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["refresh_token"] = refreshToken
        });

    public ValueTask DisposeAsync()
    {
        _semaphore.Dispose();
        return ValueTask.CompletedTask;
    }
}
