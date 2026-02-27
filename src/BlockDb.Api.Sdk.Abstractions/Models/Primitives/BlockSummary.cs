namespace BlockDb.Api.Sdk.Models.Primitives;

public sealed record BlockSummary
{
    public DateTimeOffset? BucketStart { get; init; }
    public DateTimeOffset? BucketEnd { get; init; }
    public string? BucketGranularity { get; init; }
    public long BlockCount { get; init; }
    public long MinBlockNumber { get; init; }
    public long MaxBlockNumber { get; init; }
    public long TxCount { get; init; }
    public long SuccessfulTxCount { get; init; }
    public long FailedTxCount { get; init; }
    public long UniqueSenders { get; init; }
    public long UniqueRecipients { get; init; }
    public string? GasUsed { get; init; }
    public string? GasLimit { get; init; }
    public string? BaseFeePerGasMin { get; init; }
    public string? BaseFeePerGasMax { get; init; }
    public string? BaseFeePerGasAvg { get; init; }
    public string? PriorityFeePerGasAvg { get; init; }
    public string? BurnedFees { get; init; }
    public string? NetIssuance { get; init; }
    public IReadOnlyList<FeeHistogramBucket>? FeeHistogram { get; init; }
}

public sealed record FeeHistogramBucket
{
    public int BucketIndex { get; init; }
    public string? MaxEffectiveGasPrice { get; init; }
    public long TxCount { get; init; }
}
