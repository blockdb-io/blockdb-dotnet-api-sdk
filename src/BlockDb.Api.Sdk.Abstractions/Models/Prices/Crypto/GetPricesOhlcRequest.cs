namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

/// <summary>Request for OHLCV candlestick data.</summary>
public sealed record GetPricesOhlcRequest : BaseCryptoPriceRequest
{
    /// <summary>Candle interval (e.g. <c>1m</c>, <c>5m</c>, <c>1h</c>, <c>1d</c>). Default: <c>1m</c>.</summary>
    public string? AggregationInterval { get; init; }

    /// <summary>Timezone for bucket boundaries. Default: <c>UTC</c>.</summary>
    public string? AggregationTimezone { get; init; }
}
