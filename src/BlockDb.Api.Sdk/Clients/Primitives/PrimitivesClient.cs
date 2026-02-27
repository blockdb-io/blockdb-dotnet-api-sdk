using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Primitives;

namespace BlockDb.Api.Sdk.Clients.Primitives;

internal sealed class PrimitivesClient(BlockDbHttpClient http) : IPrimitivesClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<Block>> GetBlocksAsync(
        GetBlocksRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetBlocksRequest, PagedResponse<Block>>(
            "/v1/evm/raw/blocks", request, cancellationToken);

    public Task<PagedResponse<BlockSummary>> GetBlocksSummaryAsync(
        GetBlocksSummaryRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetBlocksSummaryRequest, PagedResponse<BlockSummary>>(
            "/v1/evm/raw/blocks/summary", request, cancellationToken);

    public Task<PagedResponse<Transaction>> GetTransactionsAsync(
        GetTransactionsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetTransactionsRequest, PagedResponse<Transaction>>(
            "/v1/evm/raw/transactions", request, cancellationToken);

    public Task<PagedResponse<Log>> GetLogsAsync(
        GetLogsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetLogsRequest, PagedResponse<Log>>(
            "/v1/evm/raw/logs", request, cancellationToken);

    public Task<PagedResponse<FunctionResult>> GetFunctionResultsAsync(
        GetFunctionResultsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetFunctionResultsRequest, PagedResponse<FunctionResult>>(
            "/v1/evm/raw/function-results", request, cancellationToken);

    public Task<PagedResponse<Contract>> GetContractsAsync(
        GetContractsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetContractsRequest, PagedResponse<Contract>>(
            "/v1/evm/raw/contracts", request, cancellationToken);

    public Task<PagedResponse<InternalTransaction>> GetInternalTransactionsAsync(
        GetInternalTransactionsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetInternalTransactionsRequest, PagedResponse<InternalTransaction>>(
            "/v1/evm/raw/internal-transactions", request, cancellationToken);
}
