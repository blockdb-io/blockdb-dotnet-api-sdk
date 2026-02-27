using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Tvl;

namespace BlockDb.Api.Sdk.Clients.Tvl;

/// <summary>Client for Total Value Locked (TVL) data.</summary>
public interface ITvlClient
{
    Task<PagedResponse<TvlEntry>> GetTvlAsync(
        GetTvlRequest request,
        CancellationToken cancellationToken = default);
}
