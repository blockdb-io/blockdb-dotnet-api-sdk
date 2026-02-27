using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Yields;

public sealed record YieldRange : TrackedRecordWithParents
{
    public int ChainId { get; init; }
    public string? Id { get; init; }
    public string? PoolUid { get; init; }
    public long BlockNumber { get; init; }
    public DateTimeOffset? BlockTime { get; init; }
    public int TxIndex { get; init; }
    public int LogIndex { get; init; }
    public int TargetPeriodDays { get; init; }
    public double ObservedPeriodDays { get; init; }
    public bool IsFullPeriod { get; init; }
    public bool IsExtrapolated { get; init; }
    public string? ExtrapolationFactor { get; init; }
    public DateTimeOffset? WindowStartTime { get; init; }
    public DateTimeOffset? WindowEndTime { get; init; }
    public int RangeBps { get; init; }
    public int? LowerTick { get; init; }
    public int? UpperTick { get; init; }
    public IReadOnlyList<string>? Tokens { get; init; }
    public IReadOnlyList<string>? CurrentReserves { get; init; }
    public IReadOnlyList<string>? PositionAmounts { get; init; }
    public IReadOnlyList<string>? VolumeObserved { get; init; }
    public IReadOnlyList<string>? VolumePredicted { get; init; }
    public IReadOnlyList<string>? UserFeesObserved { get; init; }
    public IReadOnlyList<string>? UserFeesPredicted { get; init; }
    public IReadOnlyList<string>? RoiPredicted { get; init; }
}
