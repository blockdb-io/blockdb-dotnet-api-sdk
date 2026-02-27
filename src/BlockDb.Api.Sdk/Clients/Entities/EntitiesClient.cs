using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Entities;

namespace BlockDb.Api.Sdk.Clients.Entities;

internal sealed class EntitiesClient(BlockDbHttpClient http) : IEntitiesClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<Erc20Token>> GetErc20TokensAsync(
        GetErc20TokensRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetErc20TokensRequest, PagedResponse<Erc20Token>>(
            "/v1/evm/tokens/erc20", request, cancellationToken);

    public Task<PagedResponse<Erc721Token>> GetErc721TokensAsync(
        GetErc721TokensRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetErc721TokensRequest, PagedResponse<Erc721Token>>(
            "/v1/evm/tokens/erc721", request, cancellationToken);

    public Task<PagedResponse<Erc1155Token>> GetErc1155TokensAsync(
        GetErc1155TokensRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetErc1155TokensRequest, PagedResponse<Erc1155Token>>(
            "/v1/evm/tokens/erc1155", request, cancellationToken);

    public Task<PagedResponse<Pool>> GetPoolsAsync(
        GetPoolsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetPoolsRequest, PagedResponse<Pool>>(
            "/v1/evm/pools", request, cancellationToken);

    public Task<PagedResponse<FeeTerms>> GetFeeTermsAsync(
        GetFeeTermsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetFeeTermsRequest, PagedResponse<FeeTerms>>(
            "/v1/evm/pools/fee-terms", request, cancellationToken);
}
