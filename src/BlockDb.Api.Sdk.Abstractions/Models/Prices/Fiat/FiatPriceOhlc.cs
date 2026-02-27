using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Fiat;

public sealed record FiatPriceOhlc : TrackedRecordWithParents
{
    public string? Open { get; init; }
    public string? High { get; init; }
    public string? Low { get; init; }
    public string? Close { get; init; }
    public string? VolumeBase { get; init; }
    public string? VolumeQuote { get; init; }
    public DateTimeOffset? StartTimestamp { get; init; }
    public DateTimeOffset? EndTimestamp { get; init; }
    public string? Bucket { get; init; }
}
