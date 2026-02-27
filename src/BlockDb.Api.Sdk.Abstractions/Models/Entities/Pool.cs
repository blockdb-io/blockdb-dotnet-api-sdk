using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Entities;

public sealed record Pool : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? Uid { get; init; }
    public int ExchangeId { get; init; }
    public string? ContractAddress { get; init; }
    public string? PoolId { get; init; }
    public string? Factory { get; init; }
    public string? PoolManager { get; init; }
    public int TypeId { get; init; }
    public int PairNumber { get; init; }

    /// <summary>Token addresses in the pool.</summary>
    public IReadOnlyList<string>? Tokens { get; init; }
    public IReadOnlyList<string>? AssetsManagers { get; init; }

    /// <summary>Amplification parameter (stable pools).</summary>
    public string? Amp { get; init; }

    /// <summary>Token weights (weighted pools).</summary>
    public IReadOnlyList<string>? Weights { get; init; }

    /// <summary>Tick spacing (Uniswap V3-style pools).</summary>
    public int? TickSpacing { get; init; }

    public long BlockNumber { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
}
