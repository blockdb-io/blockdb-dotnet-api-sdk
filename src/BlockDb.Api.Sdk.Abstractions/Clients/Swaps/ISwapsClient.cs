using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Swaps;

namespace BlockDb.Api.Sdk.Clients.Swaps;

/// <summary>Client for DEX swap fee data.</summary>
public interface ISwapsClient
{
    Task<PagedResponse<SwapFee>> GetSwapFeesAsync(
        GetSwapFeesRequest request,
        CancellationToken cancellationToken = default);
}
