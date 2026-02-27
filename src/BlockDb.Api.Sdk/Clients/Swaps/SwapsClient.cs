using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Swaps;

namespace BlockDb.Api.Sdk.Clients.Swaps;

internal sealed class SwapsClient(BlockDbHttpClient http) : ISwapsClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<SwapFee>> GetSwapFeesAsync(
        GetSwapFeesRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetSwapFeesRequest, PagedResponse<SwapFee>>(
            "/v1/evm/swaps/fees", request, cancellationToken);
}
