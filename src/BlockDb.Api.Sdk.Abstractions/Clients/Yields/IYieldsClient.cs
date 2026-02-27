using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Yields;

namespace BlockDb.Api.Sdk.Clients.Yields;

/// <summary>Client for predicted LP yield data (full-range and concentrated-range positions).</summary>
public interface IYieldsClient
{
    /// <summary>Full-range (passive) LP yield predictions.</summary>
    Task<PagedResponse<Yield>> GetYieldsAsync(
        GetYieldsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Concentrated-range LP yield predictions at specified tick/range offsets.</summary>
    Task<PagedResponse<YieldRange>> GetYieldsRangesAsync(
        GetYieldsRangesRequest request,
        CancellationToken cancellationToken = default);
}
