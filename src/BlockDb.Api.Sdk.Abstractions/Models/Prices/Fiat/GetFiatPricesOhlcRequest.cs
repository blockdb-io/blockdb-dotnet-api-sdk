namespace BlockDb.Api.Sdk.Models.Prices.Fiat;

public sealed record GetFiatPricesOhlcRequest : BaseFiatPriceRequest
{
    public string? AggregationInterval { get; init; }
    public string? AggregationTimezone { get; init; }
}
