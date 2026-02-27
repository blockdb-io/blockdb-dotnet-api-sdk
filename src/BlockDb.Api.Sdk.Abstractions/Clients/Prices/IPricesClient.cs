using BlockDb.Api.Sdk.Clients.Prices.Crypto;
using BlockDb.Api.Sdk.Clients.Prices.Fiat;

namespace BlockDb.Api.Sdk.Clients.Prices;

/// <summary>Aggregates crypto and fiat spot price sub-clients.</summary>
public interface IPricesClient
{
    /// <summary>Crypto-to-crypto spot price data (prints, LWAP, VWAP, OHLC, impact grid, depth).</summary>
    ICryptoPricesClient Crypto { get; }

    /// <summary>Fiat-denominated spot price data (OHLC, VWAP).</summary>
    IFiatPricesClient Fiat { get; }
}
