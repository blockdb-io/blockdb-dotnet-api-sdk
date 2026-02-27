namespace BlockDb.Api.Sdk.Auth;

/// <summary>
/// Provides a valid Bearer access token for BlockDB API requests.
/// Implementations are responsible for acquisition, caching, and refresh.
/// </summary>
public interface ITokenProvider
{
    /// <summary>
    /// Returns a current, non-expired access token.
    /// The implementation may return a cached token or perform a refresh transparently.
    /// </summary>
    /// <param name="forceRefresh">
    /// When <c>true</c>, the cached token is evicted and a new one is acquired unconditionally.
    /// Use this after receiving an HTTP 401 to recover from server-side token revocation.
    /// </param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<string> GetAccessTokenAsync(bool forceRefresh = false, CancellationToken cancellationToken = default);
}
