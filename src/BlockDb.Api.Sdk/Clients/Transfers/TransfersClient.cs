using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Transfers;

namespace BlockDb.Api.Sdk.Clients.Transfers;

internal sealed class TransfersClient(BlockDbHttpClient http) : ITransfersClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<TokenTransfer>> GetTokenTransfersAsync(
        GetTokenTransfersRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetTokenTransfersRequest, PagedResponse<TokenTransfer>>(
            "/v1/evm/transfers/token-transfers", request, cancellationToken);
}
