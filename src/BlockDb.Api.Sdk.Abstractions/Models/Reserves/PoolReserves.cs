using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Reserves;

public sealed record PoolReserves : TrackedRecordWithParents
{
    public string? PoolUid { get; init; }
    public int ExchangeId { get; init; }
    public int TypeId { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }

    /// <summary>Reserve amounts per token (index-aligned with pool tokens list).</summary>
    public IReadOnlyList<string>? Reserves { get; init; }

    /// <summary>Current tick (Uniswap V3-style).</summary>
    public int? CurrentTick { get; init; }

    /// <summary>Current sqrt price Q64.96 (Uniswap V3-style).</summary>
    public string? CurrentSqrtPrice { get; init; }

    /// <summary>Current bin (Liquidity Book-style).</summary>
    public int? CurrentBin { get; init; }

    /// <summary>Per-tick/position liquidity details.</summary>
    public IReadOnlyList<ReserveDetail>? Details { get; init; }
}

public sealed record ReserveDetail
{
    public int? Tick { get; init; }
    public int? LowerTick { get; init; }
    public int? UpperTick { get; init; }
    public int? BinId { get; init; }
    public string? Liquidity { get; init; }
    public string? Amount0 { get; init; }
    public string? Amount1 { get; init; }
}
