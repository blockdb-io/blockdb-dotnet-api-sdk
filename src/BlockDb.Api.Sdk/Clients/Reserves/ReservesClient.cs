using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Reserves;

namespace BlockDb.Api.Sdk.Clients.Reserves;

internal sealed class ReservesClient(BlockDbHttpClient http) : IReservesClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<PoolReserves>> GetReservesAsync(
        GetReservesRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetReservesRequest, PagedResponse<PoolReserves>>(
            "/v1/evm/reserves", request, cancellationToken);
}
