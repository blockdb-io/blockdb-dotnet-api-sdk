using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Prices.Fiat;

namespace BlockDb.Api.Sdk.Clients.Prices.Fiat;

/// <summary>Client for fiat-denominated spot price data.</summary>
public interface IFiatPricesClient
{
    Task<PagedResponse<FiatPriceOhlc>> GetOhlcAsync(
        GetFiatPricesOhlcRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<FiatPriceVwap>> GetVwapAsync(
        GetFiatPricesVwapRequest request,
        CancellationToken cancellationToken = default);
}
