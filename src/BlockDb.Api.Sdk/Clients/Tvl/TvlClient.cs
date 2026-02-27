using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Tvl;

namespace BlockDb.Api.Sdk.Clients.Tvl;

internal sealed class TvlClient(BlockDbHttpClient http) : ITvlClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<TvlEntry>> GetTvlAsync(
        GetTvlRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetTvlRequest, PagedResponse<TvlEntry>>(
            "/v1/evm/tvl", request, cancellationToken);
}
