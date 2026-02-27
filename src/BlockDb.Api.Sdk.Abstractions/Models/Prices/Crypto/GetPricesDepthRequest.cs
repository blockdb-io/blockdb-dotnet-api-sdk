namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

/// <summary>Request for liquidity depth at a given offset.</summary>
public sealed record GetPricesDepthRequest : BaseCryptoPriceRequest
{
    /// <summary>Depth offset in basis points. Default: 100.</summary>
    public int? DepthOffsetBps { get; init; }
}
