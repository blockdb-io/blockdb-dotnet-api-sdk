using BlockDb.Api.Sdk.Clients.Entities;
using BlockDb.Api.Sdk.Clients.Lineage;
using BlockDb.Api.Sdk.Clients.Prices;
using BlockDb.Api.Sdk.Clients.Primitives;
using BlockDb.Api.Sdk.Clients.Reserves;
using BlockDb.Api.Sdk.Clients.Swaps;
using BlockDb.Api.Sdk.Clients.Transfers;
using BlockDb.Api.Sdk.Clients.Tvl;
using BlockDb.Api.Sdk.Clients.Verification;
using BlockDb.Api.Sdk.Clients.Yields;

namespace BlockDb.Api.Sdk;

/// <summary>
/// Top-level entry point for the BlockDB .NET SDK.
/// <para>
/// Instantiate via dependency injection using <c>services.AddBlockDbClient()</c>,
/// or directly with <see cref="BlockDbClientFactory.Create"/>.
/// </para>
/// </summary>
public sealed class BlockDbClient(
    IPrimitivesClient primitives,
    IEntitiesClient entities,
    ITransfersClient transfers,
    ISwapsClient swaps,
    IPricesClient prices,
    ITvlClient tvl,
    IReservesClient reserves,
    IYieldsClient yields,
    ILineageClient lineage,
    IVerificationClient verification) : IBlockDbClient
{
    /// <summary>Raw EVM primitives: blocks, transactions, logs, contracts, function results, internal transactions.</summary>
    public IPrimitivesClient Primitives { get; } = primitives;

    /// <summary>EVM entities: ERC-20/721/1155 tokens, DEX pools, pool fee terms.</summary>
    public IEntitiesClient Entities { get; } = entities;

    /// <summary>Token transfers (native, ERC-20/721/1155).</summary>
    public ITransfersClient Transfers { get; } = transfers;

    /// <summary>DEX swap fees.</summary>
    public ISwapsClient Swaps { get; } = swaps;

    /// <summary>Spot price data (crypto and fiat).</summary>
    public IPricesClient Prices { get; } = prices;

    /// <summary>Total Value Locked snapshots.</summary>
    public ITvlClient Tvl { get; } = tvl;

    /// <summary>On-chain pool reserve data.</summary>
    public IReservesClient Reserves { get; } = reserves;

    /// <summary>Predicted LP yield data (full-range and concentrated-range).</summary>
    public IYieldsClient Yields { get; } = yields;

    /// <summary>Data lineage and provenance tracing.</summary>
    public ILineageClient Lineage { get; } = lineage;

    /// <summary>Cryptographic verification (receipt root, logs bloom).</summary>
    public IVerificationClient Verification { get; } = verification;
}
