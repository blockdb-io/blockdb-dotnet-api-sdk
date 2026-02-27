namespace BlockDb.Api.Sdk.Models.Common;

/// <summary>
/// Extension methods for iterating all pages of a paginated BlockDB endpoint.
/// </summary>
public static class PaginationExtensions
{
    /// <summary>
    /// Lazily enumerates all pages by repeatedly calling <paramref name="fetchPage"/>
    /// until no further cursor is returned.
    /// </summary>
    /// <typeparam name="TRequest">The request type (must derive from <see cref="PagedChainRequest"/>).</typeparam>
    /// <typeparam name="TItem">The item type in each page.</typeparam>
    /// <param name="initialRequest">The initial request (with optional Limit set).</param>
    /// <param name="fetchPage">
    /// A delegate that calls the SDK method; receives the request with the current cursor applied.
    /// </param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An async stream of individual items across all pages.</returns>
    public static async IAsyncEnumerable<TItem> GetAllItemsAsync<TRequest, TItem>(
        TRequest initialRequest,
        Func<TRequest, CancellationToken, Task<PagedResponse<TItem>>> fetchPage,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TRequest : PagedChainRequest
    {
        string? cursor = null;

        do
        {
            var request = cursor is null
                ? initialRequest
                : initialRequest with { Cursor = cursor };

            var page = await fetchPage(request, cancellationToken).ConfigureAwait(false);

            foreach (var item in page.Data)
                yield return item;

            cursor = page.Cursor;
        }
        while (cursor is not null);
    }
}
