namespace BlockDb.Api.Sdk;

/// <summary>
/// Configuration options for the BlockDB SDK client.
/// </summary>
public sealed class BlockDbClientOptions
{
    /// <summary>OAuth 2.0 Client ID issued by BlockDB.</summary>
    public required string ClientId { get; set; }

    /// <summary>OAuth 2.0 Client Secret issued by BlockDB.</summary>
    public required string ClientSecret { get; set; }

    /// <summary>
    /// The base URL of the BlockDB data API.
    /// Defaults to <c>https://api.blockdb.io</c>.
    /// </summary>
    public string ApiBaseUrl { get; set; } = "https://api.blockdb.io";

    /// <summary>
    /// The base URL of the BlockDB authentication service.
    /// Defaults to <c>https://user.blockdb.io</c>.
    /// </summary>
    public string AuthBaseUrl { get; set; } = "https://user.blockdb.io";

    /// <summary>
    /// OAuth 2.0 scopes to request.
    /// Defaults to <c>offline_access api</c>.
    /// </summary>
    public string Scopes { get; set; } = "offline_access api";

    /// <summary>
    /// How many seconds before token expiry to proactively refresh.
    /// Defaults to 60 seconds.
    /// </summary>
    public int TokenRefreshBufferSeconds { get; set; } = 60;

    /// <summary>
    /// HTTP request timeout for API calls.
    /// Defaults to 30 seconds.
    /// </summary>
    public TimeSpan HttpTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Enables client-side rate limiting to prevent exceeding the API's request quota.
    /// Defaults to <c>true</c>.
    /// </summary>
    public bool EnableRateLimiting { get; set; } = true;

    /// <summary>
    /// Maximum number of requests per second sent to the BlockDB API.
    /// Only effective when <see cref="EnableRateLimiting"/> is <c>true</c>.
    /// Defaults to 100.
    /// </summary>
    public int MaxRequestsPerSecond { get; set; } = 100;

    /// <summary>
    /// Enables automatic retry on transient failures (429, 5xx, network errors).
    /// Defaults to <c>true</c>.
    /// </summary>
    public bool EnableRetry { get; set; } = true;

    /// <summary>
    /// Maximum number of retry attempts after the initial request.
    /// Only effective when <see cref="EnableRetry"/> is <c>true</c>.
    /// Defaults to 3.
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Base delay for exponential backoff between retries.
    /// The actual delay is <c>RetryBaseDelay * 2^(attempt-1)</c>, unless a
    /// <c>Retry-After</c> header is present in the response.
    /// Defaults to 500 ms.
    /// </summary>
    public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromMilliseconds(500);
}
