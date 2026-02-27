using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Prices.Crypto;

public sealed record PriceImpactGrid : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? PoolUid { get; init; }
    public int ExchangeId { get; init; }
    public int TypeId { get; init; }
    public string? CurrentPrice { get; init; }
    public int GridStepBps { get; init; }
    public int GridRadiusBps { get; init; }
    public int GridPoints { get; init; }
    public IReadOnlyList<ImpactGridPoint>? Points { get; init; }
    public long GenesisBlockNumber { get; init; }
    public DateTimeOffset? GenesisBlockTime { get; init; }
    public int GenesisTxIndex { get; init; }
    public int GenesisLogIndex { get; init; }
}

public sealed record ImpactGridPoint
{
    public int OffsetBpsAbs { get; init; }
    public string? SizeIn { get; init; }
    public string? SizeOut { get; init; }
    public string? PriceAtPoint { get; init; }
}
