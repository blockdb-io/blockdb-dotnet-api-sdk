using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Fiat;

/// <summary>Base request for fiat-denominated spot price endpoints.</summary>
public abstract record BaseFiatPriceRequest : BlockRangeRequest
{
    /// <summary>Base token contract address.</summary>
    public required string BaseTokenAddress { get; init; }

    /// <summary>ISO-4217 fiat currency code (e.g. <c>USD</c>, <c>EUR</c>).</summary>
    public required string QuoteCurrencyCode { get; init; }

    public int[]? ExchangeIds { get; init; }
    public string[]? PoolUids { get; init; }
}
