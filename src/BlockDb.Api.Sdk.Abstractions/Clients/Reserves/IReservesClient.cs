using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Reserves;

namespace BlockDb.Api.Sdk.Clients.Reserves;

/// <summary>Client for on-chain pool reserve data.</summary>
public interface IReservesClient
{
    Task<PagedResponse<PoolReserves>> GetReservesAsync(
        GetReservesRequest request,
        CancellationToken cancellationToken = default);
}
