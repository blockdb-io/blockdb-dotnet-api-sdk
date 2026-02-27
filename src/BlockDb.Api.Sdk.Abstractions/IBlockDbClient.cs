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
/// Top-level contract for the BlockDB .NET SDK client.
/// Inject this interface in consuming code to keep your application
/// decoupled from the concrete implementation and testable with mocks.
/// </summary>
public interface IBlockDbClient
{
    /// <summary>Raw EVM primitives: blocks, transactions, logs, contracts, function results, internal transactions.</summary>
    IPrimitivesClient Primitives { get; }

    /// <summary>EVM entities: ERC-20/721/1155 tokens, DEX pools, pool fee terms.</summary>
    IEntitiesClient Entities { get; }

    /// <summary>Token transfers (native, ERC-20/721/1155).</summary>
    ITransfersClient Transfers { get; }

    /// <summary>DEX swap fees.</summary>
    ISwapsClient Swaps { get; }

    /// <summary>Spot price data (crypto and fiat).</summary>
    IPricesClient Prices { get; }

    /// <summary>Total Value Locked snapshots.</summary>
    ITvlClient Tvl { get; }

    /// <summary>On-chain pool reserve data.</summary>
    IReservesClient Reserves { get; }

    /// <summary>Predicted LP yield data (full-range and concentrated-range).</summary>
    IYieldsClient Yields { get; }

    /// <summary>Data lineage and provenance tracing.</summary>
    ILineageClient Lineage { get; }

    /// <summary>Cryptographic verification (receipt root, logs bloom).</summary>
    IVerificationClient Verification { get; }
}
