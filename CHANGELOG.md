# Changelog

All notable changes to the BlockDB .NET SDK are documented here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
This project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## 0.1

### Added
- Initial release of `BlockDb.Api.Sdk` and `BlockDb.Api.Sdk.Abstractions`.
- OAuth 2.0 Client Credentials flow with automatic token refresh and in-memory caching.
- Strongly typed clients for all 31 EVM endpoints:
  - Primitives (blocks, transactions, logs, contracts, internal transactions, function results)
  - Entities (ERC-20, ERC-721, ERC-1155 tokens, pools, fee terms)
  - Transfers, Swaps
  - Prices (crypto OHLC, VWAP, LWAP, prints, depth, impact grid; fiat OHLC, VWAP)
  - TVL, Reserves, Yields
  - Lineage (parents, genesis, records)
  - Verification
- Cursor-based pagination with `PaginationExtensions.GetAllItemsAsync`.
- Structured exception hierarchy: `BlockDbException`, `BlockDbAuthException`, `BlockDbApiException`.
- `IServiceCollection` extension for ASP.NET Core / hosted service DI registration.
- `BlockDbClientFactory` for standalone (non-DI) usage.
- Full .NET 10 support with C# 14 language features.
