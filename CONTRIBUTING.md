# Contributing to the BlockDB .NET SDK

Thank you for your interest in contributing! This document explains how to get started.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An IDE with C# support: Visual Studio 2022+, Rider, or VS Code with the C# extension

## Getting Started

```bash
git clone https://github.com/blockdb/blockdb-dotnet-sdk.git
cd blockdb-dotnet-sdk
dotnet restore
dotnet build
dotnet test
```

## Project Structure

```
src/
  BlockDb.Api.Sdk.Abstractions/   # Public interfaces, models, exceptions — no implementation
  BlockDb.Api.Sdk/                # Concrete implementation (HTTP, auth, clients)
tests/
  BlockDb.Api.Sdk.Tests/          # xUnit unit tests
```

## Coding Guidelines

- **Target framework**: `net10.0`, language version `14`.
- **Style**: Follow the existing patterns — primary constructors, `record` models, `required` properties.
- **No static state**: All dependencies must be injected.
- **Public API changes** must be reflected in both the `Abstractions` project and the implementation.
- **Tests required**: New behaviour should be covered by a unit test. Mock HTTP with `FakeHttpMessageHandler`.

## Pull Requests

1. Fork the repository and create a feature branch (`feat/my-feature`).
2. Ensure `dotnet build` and `dotnet test` both pass with zero warnings.
3. Update `CHANGELOG.md` under `[Unreleased]`.
4. Open a pull request — describe *what* changed and *why*.

## Reporting Issues

Please use [GitHub Issues](https://github.com/blockdb/blockdb-dotnet-sdk/issues) and include:
- SDK version
- .NET version
- Minimal reproduction code
- Expected vs. actual behaviour
