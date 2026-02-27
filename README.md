# BlockDB .NET SDK

Official .NET SDK for the [BlockDB API](https://docs.blockdb.io) — institutional-grade EVM blockchain data at scale.

- **Target framework**: .NET 8
- **Authentication**: OAuth 2.0 Client Credentials with automatic token refresh
- **Endpoints**: All 31 EVM endpoints across Primitives, Entities, Transfers, Swaps, Prices, TVL, Reserves, Yields, Lineage, and Verification
- **Design**: Clean Architecture, SOLID principles, DI-first, fully async

---

## Installation

```bash
dotnet add package BlockDb.Api.Sdk
```

---

## Quick Start

### With Dependency Injection (ASP.NET Core / Generic Host)

```csharp
// Program.cs
builder.Services.AddBlockDbClient(options =>
{
    options.ClientId = Environment.GetEnvironmentVariable("BLOCKDB_CLIENT_ID")!;
    options.ClientSecret = Environment.GetEnvironmentVariable("BLOCKDB_CLIENT_SECRET")!;
});

// Inject BlockDbClient wherever you need it
public class MyService
{
    private readonly BlockDbClient _blockDb;

    public MyService(BlockDbClient blockDb) => _blockDb = blockDb;

    public async Task<IReadOnlyList<Block>> GetRecentBlocksAsync(CancellationToken ct)
    {
        var response = await _blockDb.Primitives.GetBlocksAsync(new GetBlocksRequest
        {
            ChainId = 1,
            FromBlock = 21_000_000,
            ToBlock   = 21_001_000,
            Limit     = 100
        }, ct);

        return response.Data;
    }
}
```

### Without DI (Console / Scripts)

```csharp
using BlockDb.Api.Sdk;

var client = BlockDbClientFactory.Create(new BlockDbClientOptions
{
    ClientId     = Environment.GetEnvironmentVariable("BLOCKDB_CLIENT_ID")!,
    ClientSecret = Environment.GetEnvironmentVariable("BLOCKDB_CLIENT_SECRET")!,
});

var blocks = await client.Primitives.GetBlocksAsync(new GetBlocksRequest
{
    ChainId   = 1,
    FromBlock = 21_000_000,
    ToBlock   = 21_001_000,
});

Console.WriteLine($"Fetched {blocks.Count} blocks.");
```

---

## Authentication

The SDK handles OAuth 2.0 entirely on your behalf:

1. On the first API call, it acquires a token via the `client_credentials` grant.
2. Tokens are cached in memory and reused until they are within `TokenRefreshBufferSeconds` (default: 60s) of expiry.
3. If a `refresh_token` was issued, it is used for renewal; otherwise the SDK falls back to a fresh `client_credentials` grant.
4. On `401 Unauthorized`, the SDK automatically retries with a fresh token once before surfacing the error.

No configuration is required beyond `ClientId` and `ClientSecret`.

---

## Pagination

Every list endpoint returns a `PagedResponse<T>` with a `Cursor` property. Pass the cursor back in the next request to retrieve the following page.

**Manual paging:**

```csharp
string? cursor = null;
do
{
    var page = await client.Primitives.GetTransactionsAsync(new GetTransactionsRequest
    {
        ChainId   = 1,
        FromBlock = 20_000_000,
        ToBlock   = 20_100_000,
        Limit     = 1000,
        Cursor    = cursor,
    });

    ProcessBatch(page.Data);
    cursor = page.Cursor;
}
while (cursor is not null);
```

**Automatic all-pages streaming (using `PaginationExtensions`):**

```csharp
using BlockDb.Api.Sdk.Models.Common;

await foreach (var tx in PaginationExtensions.GetAllItemsAsync(
    new GetTransactionsRequest { ChainId = 1, FromBlock = 20_000_000, ToBlock = 20_100_000 },
    (req, ct) => client.Primitives.GetTransactionsAsync(req, ct)))
{
    Console.WriteLine(tx.TxHash);
}
```

---

## Error Handling

| Exception | When thrown |
|---|---|
| `BlockDbAuthException` | Token acquisition or refresh failed |
| `BlockDbApiException` | API returned a non-2xx response |
| `BlockDbException` | Base class; network / serialization failures |

```csharp
try
{
    var result = await client.Primitives.GetBlocksAsync(request);
}
catch (BlockDbApiException ex) when (ex.ErrorCode == "RATE_LIMIT_EXCEEDED")
{
    Console.WriteLine($"Rate limited. Retry after backoff. Details: {ex.ErrorDetails}");
}
catch (BlockDbApiException ex)
{
    Console.WriteLine($"API error {ex.StatusCode}: [{ex.ErrorCode}] {ex.ErrorMessage}");
}
catch (BlockDbAuthException ex)
{
    Console.WriteLine($"Auth failure: {ex.Message}");
}
```

---

## Endpoint Reference

### Primitives

```csharp
// Raw blocks
var blocks = await client.Primitives.GetBlocksAsync(new GetBlocksRequest
{
    ChainId = 1, FromBlock = 12_000_000, ToBlock = 12_001_000
});

// Block statistics with fee histogram
var summary = await client.Primitives.GetBlocksSummaryAsync(new GetBlocksSummaryRequest
{
    ChainId = 1, FromTimestamp = DateTimeOffset.UtcNow.AddDays(-1),
    IncludeFeeHistogram = true, BucketGranularity = "hour"
});

// Transactions
var txs = await client.Primitives.GetTransactionsAsync(new GetTransactionsRequest
{
    ChainId = 1, TxHashes = new[] { "0xabc..." }
});

// Event logs
var logs = await client.Primitives.GetLogsAsync(new GetLogsRequest
{
    ChainId = 1, TopicZeros = new[] { "0xddf252ad..." } // ERC-20 Transfer
});

// Contracts deployed in a block range
var contracts = await client.Primitives.GetContractsAsync(new GetContractsRequest
{
    ChainId = 1, FromBlock = 20_000_000, ToBlock = 20_000_100
});

// Internal transactions (traces)
var internals = await client.Primitives.GetInternalTransactionsAsync(
    new GetInternalTransactionsRequest
    {
        ChainId = 1, CallTypes = new[] { "CALL" }, TxSuccess = true, FromBlock = 20_000_000, ToBlock = 20_000_001
    });
```

### Entities

```csharp
// ERC-20 token metadata
var tokens = await client.Entities.GetErc20TokensAsync(new GetErc20TokensRequest
{
    ChainId = 1, ContractAddress = "0xa0b86991c6218b36c1d19d4a2e9eb0ce3606eb48" // USDC
});

// DEX pools
var pools = await client.Entities.GetPoolsAsync(new GetPoolsRequest
{
    ChainId = 1, ExchangeIds = new[] { 1 } // Uniswap V3
});
```

### Transfers

```csharp
var transfers = await client.Transfers.GetTokenTransfersAsync(new GetTokenTransfersRequest
{
    ChainId      = 1,
    ToAddress    = "0xd8dA6BF26964aF9D7eEd9e03E53415D37aA96045",
    TransferType = new[] { "erc20" },
    FromBlock    = 20_000_000, ToBlock = 20_100_000
});
```

### Prices (Crypto)

```csharp
// 1-minute OHLCV candles
var candles = await client.Prices.Crypto.GetOhlcAsync(new GetPricesOhlcRequest
{
    ChainId            = 1,
    BaseTokenAddress   = "0xc02aaa39b223fe8d0a0e5c4f27ead9083c756cc2", // WETH
    QuoteTokenAddress  = "0xa0b86991c6218b36c1d19d4a2e9eb0ce3606eb48", // USDC
    AggregationInterval = "1m",
    FromTimestamp      = DateTimeOffset.UtcNow.AddHours(-1),
});

// VWAP over a block range
var vwap = await client.Prices.Crypto.GetVwapAsync(new GetPricesVwapRequest
{
    ChainId           = 1,
    BaseTokenAddress  = "0xc02aaa...",
    QuoteTokenAddress = "0xa0b869...",
    FromBlock         = 21_000_000, ToBlock = 21_000_100
});
```

### Prices (Fiat)

```csharp
var fiatOhlc = await client.Prices.Fiat.GetOhlcAsync(new GetFiatPricesOhlcRequest
{
    ChainId             = 1,
    BaseTokenAddress    = "0xc02aaa39b223fe8d0a0e5c4f27ead9083c756cc2",
    QuoteCurrencyCode   = "USD",
    AggregationInterval = "1h",
    FromTimestamp       = DateTimeOffset.UtcNow.AddDays(-7),
});
```

### TVL / Reserves / Yields

```csharp
var tvl = await client.Tvl.GetTvlAsync(new GetTvlRequest
{
    ChainId = 1, MinTvlUsd = 1_000_000m, FromBlock = 21_000_000, ToBlock = 21_001_000
});

var reserves = await client.Reserves.GetReservesAsync(new GetReservesRequest
{
    ChainId = 1, PoolUids = new[] { "some-pool-uid" }
});

var yields = await client.Yields.GetYieldsAsync(new GetYieldsRequest
{
    ChainId = 1, TargetPeriodDays = 7, ExchangeIds = new[] { 1 }
});
```

### Lineage

```csharp
// Trace a record's data provenance
var genesis = await client.Lineage.GetGenesisAsync(new GetLineageGenesisRequest
{
    ChainId   = 1,
    TracingId = "some-tracing-id"
});

// Walk the parent chain
var parents = await client.Lineage.GetParentsAsync(new GetLineageParentsRequest
{
    ChainId   = 1,
    TracingId = "some-tracing-id",
    MaxDepth  = 3
});
```

### Verification

```csharp
// Cryptographically verify a block's receipt root
var verification = await client.Verification.VerifyReceiptRootAsync(new VerifyReceiptRootRequest
{
    ChainId     = 1,
    BlockNumber = 21_000_000,
    BlockHash   = "0xabc...",
    ReceiptRoot = "0xdef...",
    Transactions = new[]
    {
        new ReceiptTransaction
        {
            Index             = 0,
            Status            = 1,
            CumulativeGasUsed = 21000,
            Logs              = Array.Empty<ReceiptLog>()
        }
    }
});

Console.WriteLine($"Receipt root matches: {verification.Data[0].IsIdentical}");
```

---

## Custom HttpMessageHandler (for Testing)

```csharp
// Inject a mock handler for integration tests
var client = BlockDbClientFactory.Create(
    options,
    apiHttpMessageHandler: new MyMockHandler());
```

Or with DI:

```csharp
services.AddBlockDbClient(
    options => { /* ... */ },
    configureApiHttpClient: builder => builder
        .ConfigurePrimaryHttpMessageHandler(() => new MyMockHandler()));
```

---

## Custom Logging

The SDK uses `Microsoft.Extensions.Logging` throughout. Plug in any compatible logging provider (Serilog, NLog, etc.):

```csharp
builder.Services.AddLogging(logging =>
    logging.AddSerilog());
```

Log levels used:
- `Debug` — token acquisition/refresh, per-request path
- `Warning` — API error responses, token refresh fallback

---

## Project Structure

```
src/BlockDb.Api.Sdk/
├── BlockDbClient.cs                    # Main entry point
├── BlockDbClientFactory.cs             # Factory for non-DI usage
├── BlockDbClientOptions.cs             # Configuration options
├── BlockDbHttpClientNames.cs           # Named HttpClient keys
├── ServiceCollectionExtensions.cs      # DI registration
│
├── Auth/
│   ├── ITokenProvider.cs               # Token provider abstraction
│   ├── OAuthTokenProvider.cs           # OAuth 2.0 client_credentials impl
│   ├── AuthenticatingHandler.cs        # DelegatingHandler injecting Bearer token
│   └── TokenResponse.cs               # Token endpoint DTO
│
├── Http/
│   └── BlockDbHttpClient.cs           # JSON transport with error mapping
│
├── Exceptions/
│   ├── BlockDbException.cs            # Base exception
│   ├── BlockDbApiException.cs         # Structured API error
│   └── BlockDbAuthException.cs        # Auth failure
│
├── Models/
│   ├── Common/                        # PagedRequest, PagedResponse, ResponseMeta
│   ├── Primitives/                    # Block, Transaction, Log, Contract, ...
│   ├── Entities/                      # Erc20Token, Pool, FeeTerms, ...
│   ├── Transfers/                     # TokenTransfer
│   ├── Swaps/                         # SwapFee
│   ├── Prices/Crypto/                 # PricePrint, PriceVwap, PriceOhlc, ...
│   ├── Prices/Fiat/                   # FiatPriceOhlc, FiatPriceVwap
│   ├── Tvl/                           # TvlEntry
│   ├── Reserves/                      # PoolReserves
│   ├── Yields/                        # Yield, YieldRange
│   ├── Lineage/                       # LineageGenesis, LineageParent, LineageRecord
│   └── Verification/                  # ReceiptRootVerification, LogsBloomVerification
│
└── Clients/
    ├── Primitives/                    # IPrimitivesClient + PrimitivesClient
    ├── Entities/                      # IEntitiesClient + EntitiesClient
    ├── Transfers/                     # ITransfersClient + TransfersClient
    ├── Swaps/                         # ISwapsClient + SwapsClient
    ├── Prices/Crypto/                 # ICryptoPricesClient + CryptoPricesClient
    ├── Prices/Fiat/                   # IFiatPricesClient + FiatPricesClient
    ├── Prices/                        # IPricesClient + PricesClient
    ├── Tvl/                           # ITvlClient + TvlClient
    ├── Reserves/                      # IReservesClient + ReservesClient
    ├── Yields/                        # IYieldsClient + YieldsClient
    ├── Lineage/                       # ILineageClient + LineageClient
    └── Verification/                  # IVerificationClient + VerificationClient
```

---

## Design Principles

- **SOLID**: Each client interface has a single responsibility; implementations are sealed and depend on abstractions.
- **DI-first**: All components are registered as transient services; `BlockDbClient` is the single composition root.
- **No static state**: Token caching lives inside `OAuthTokenProvider` which is registered as a singleton, scoped to the DI container lifetime.
- **Testable**: Swap out `ITokenProvider`, `BlockDbHttpClient`, or individual `I*Client` implementations in tests.
- **Extensible**: Add new endpoints by implementing a new `I*Client` + `*Client` pair and wiring them into `BlockDbClient` and `ServiceCollectionExtensions`.
- **Precision-preserving**: Large numeric values (wei, fees, amounts) are modeled as `string` throughout to avoid floating-point loss.
