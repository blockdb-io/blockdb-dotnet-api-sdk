using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Prices.Crypto;

namespace BlockDb.Api.Sdk.Clients.Prices.Crypto;

internal sealed class CryptoPricesClient(BlockDbHttpClient http) : ICryptoPricesClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<PricePrint>> GetPrintsAsync(
        GetPricesPrintsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetPricesPrintsRequest, PagedResponse<PricePrint>>(
            "/v1/evm/prices/spot/crypto/prints", request, cancellationToken);

    public Task<PagedResponse<PriceLwap>> GetLwapAsync(
        GetPricesLwapRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetPricesLwapRequest, PagedResponse<PriceLwap>>(
            "/v1/evm/prices/spot/crypto/lwap", request, cancellationToken);

    public Task<PagedResponse<PriceVwap>> GetVwapAsync(
        GetPricesVwapRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetPricesVwapRequest, PagedResponse<PriceVwap>>(
            "/v1/evm/prices/spot/crypto/vwap", request, cancellationToken);

    public Task<PagedResponse<PriceOhlc>> GetOhlcAsync(
        GetPricesOhlcRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetPricesOhlcRequest, PagedResponse<PriceOhlc>>(
            "/v1/evm/prices/spot/crypto/ohlc", request, cancellationToken);

    public Task<PagedResponse<PriceImpactGrid>> GetImpactGridAsync(
        GetPricesImpactGridRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetPricesImpactGridRequest, PagedResponse<PriceImpactGrid>>(
            "/v1/evm/prices/spot/crypto/impact-grid", request, cancellationToken);

    public Task<PagedResponse<PriceDepth>> GetDepthAsync(
        GetPricesDepthRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetPricesDepthRequest, PagedResponse<PriceDepth>>(
            "/v1/evm/prices/spot/crypto/depth", request, cancellationToken);
}
