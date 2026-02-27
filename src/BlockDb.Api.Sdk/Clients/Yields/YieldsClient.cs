using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Yields;

namespace BlockDb.Api.Sdk.Clients.Yields;

internal sealed class YieldsClient(BlockDbHttpClient http) : IYieldsClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<Yield>> GetYieldsAsync(
        GetYieldsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetYieldsRequest, PagedResponse<Yield>>(
            "/v1/evm/yields", request, cancellationToken);

    public Task<PagedResponse<YieldRange>> GetYieldsRangesAsync(
        GetYieldsRangesRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetYieldsRangesRequest, PagedResponse<YieldRange>>(
            "/v1/evm/yields/ranges", request, cancellationToken);
}
