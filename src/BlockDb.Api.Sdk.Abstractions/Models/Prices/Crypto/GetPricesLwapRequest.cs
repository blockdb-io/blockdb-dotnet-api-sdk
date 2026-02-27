namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

/// <summary>Request for Liquidity-Weighted Average Price (LWAP).</summary>
public sealed record GetPricesLwapRequest : BaseCryptoPriceRequest
{
    /// <summary>Depth offset in basis points for liquidity weighting. Default: 100.</summary>
    public int? DepthOffsetBps { get; init; }
}
