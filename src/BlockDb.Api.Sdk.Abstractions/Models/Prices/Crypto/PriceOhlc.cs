using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

public sealed record PriceOhlc : TrackedRecordWithParents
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
