using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Prices.Crypto;

namespace BlockDb.Api.Sdk.Clients.Prices.Crypto;

/// <summary>Client for on-chain crypto-to-crypto spot price data.</summary>
public interface ICryptoPricesClient
{
    /// <summary>Individual swap execution prices.</summary>
    Task<PagedResponse<PricePrint>> GetPrintsAsync(
        GetPricesPrintsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Liquidity-Weighted Average Price per pool state.</summary>
    Task<PagedResponse<PriceLwap>> GetLwapAsync(
        GetPricesLwapRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Volume-Weighted Average Price over a block range.</summary>
    Task<PagedResponse<PriceVwap>> GetVwapAsync(
        GetPricesVwapRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>OHLCV candlestick data at the requested interval.</summary>
    Task<PagedResponse<PriceOhlc>> GetOhlcAsync(
        GetPricesOhlcRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Price impact grid showing liquidity at discrete offset levels.</summary>
    Task<PagedResponse<PriceImpactGrid>> GetImpactGridAsync(
        GetPricesImpactGridRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Single-sided liquidity depth at a given offset in basis points.</summary>
    Task<PagedResponse<PriceDepth>> GetDepthAsync(
        GetPricesDepthRequest request,
        CancellationToken cancellationToken = default);
}
