using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Transfers;

namespace BlockDb.Api.Sdk.Clients.Transfers;

/// <summary>Client for token transfer data (native, ERC-20/721/1155).</summary>
public interface ITransfersClient
{
    Task<PagedResponse<TokenTransfer>> GetTokenTransfersAsync(
        GetTokenTransfersRequest request,
        CancellationToken cancellationToken = default);
}
