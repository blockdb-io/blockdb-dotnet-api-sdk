using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Prices.Fiat;

namespace BlockDb.Api.Sdk.Clients.Prices.Fiat;

internal sealed class FiatPricesClient(BlockDbHttpClient http) : IFiatPricesClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<FiatPriceOhlc>> GetOhlcAsync(
        GetFiatPricesOhlcRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetFiatPricesOhlcRequest, PagedResponse<FiatPriceOhlc>>(
            "/v1/evm/prices/spot/fiat/ohlc", request, cancellationToken);

    public Task<PagedResponse<FiatPriceVwap>> GetVwapAsync(
        GetFiatPricesVwapRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetFiatPricesVwapRequest, PagedResponse<FiatPriceVwap>>(
            "/v1/evm/prices/spot/fiat/vwap", request, cancellationToken);
}
