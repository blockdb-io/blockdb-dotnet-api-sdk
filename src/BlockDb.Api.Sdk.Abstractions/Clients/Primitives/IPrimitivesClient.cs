using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Primitives;

namespace BlockDb.Api.Sdk.Clients.Primitives;

/// <summary>
/// Client for EVM primitives: raw blocks, transactions, logs, contracts,
/// function results, and internal transactions.
/// </summary>
public interface IPrimitivesClient
{
    /// <summary>Retrieve raw EVM blocks.</summary>
    Task<PagedResponse<Block>> GetBlocksAsync(
        GetBlocksRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve aggregated block statistics with optional fee histograms.</summary>
    Task<PagedResponse<BlockSummary>> GetBlocksSummaryAsync(
        GetBlocksSummaryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve EVM transactions.</summary>
    Task<PagedResponse<Transaction>> GetTransactionsAsync(
        GetTransactionsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve EVM event logs.</summary>
    Task<PagedResponse<Log>> GetLogsAsync(
        GetLogsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve on-chain view function results.</summary>
    Task<PagedResponse<FunctionResult>> GetFunctionResultsAsync(
        GetFunctionResultsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve deployed contracts.</summary>
    Task<PagedResponse<Contract>> GetContractsAsync(
        GetContractsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve internal (trace-level) transactions.</summary>
    Task<PagedResponse<InternalTransaction>> GetInternalTransactionsAsync(
        GetInternalTransactionsRequest request,
        CancellationToken cancellationToken = default);
}
