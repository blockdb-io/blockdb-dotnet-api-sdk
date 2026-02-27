namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

/// <summary>Request for price impact grid (liquidity depth at discrete offset levels).</summary>
public sealed record GetPricesImpactGridRequest : BaseCryptoPriceRequest
{
    /// <summary>Grid step size in basis points. Default: 10.</summary>
    public int? GridStepBps { get; init; }

    /// <summary>Total grid radius in basis points. Default: 1000.</summary>
    public int? GridRadiusBps { get; init; }
}
