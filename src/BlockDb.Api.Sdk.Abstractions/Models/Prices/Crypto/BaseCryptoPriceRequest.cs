using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

/// <summary>Base request for all crypto spot price endpoints.</summary>
public abstract record BaseCryptoPriceRequest : BlockRangeRequest
{
    /// <summary>Base token contract address (e.g. WETH).</summary>
    public required string BaseTokenAddress { get; init; }

    /// <summary>Quote token contract address (e.g. USDC).</summary>
    public required string QuoteTokenAddress { get; init; }

    public int[]? ExchangeIds { get; init; }
    public string[]? PoolUids { get; init; }
}
