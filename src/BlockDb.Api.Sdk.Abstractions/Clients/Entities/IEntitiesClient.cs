using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Entities;

namespace BlockDb.Api.Sdk.Clients.Entities;

/// <summary>
/// Client for EVM entities: ERC-20/721/1155 tokens, DEX pools, and pool fee terms.
/// </summary>
public interface IEntitiesClient
{
    Task<PagedResponse<Erc20Token>> GetErc20TokensAsync(
        GetErc20TokensRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<Erc721Token>> GetErc721TokensAsync(
        GetErc721TokensRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<Erc1155Token>> GetErc1155TokensAsync(
        GetErc1155TokensRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<Pool>> GetPoolsAsync(
        GetPoolsRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<FeeTerms>> GetFeeTermsAsync(
        GetFeeTermsRequest request,
        CancellationToken cancellationToken = default);
}
