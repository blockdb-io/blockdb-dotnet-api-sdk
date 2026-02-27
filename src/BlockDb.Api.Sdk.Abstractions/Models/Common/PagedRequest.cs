namespace BlockDb.Api.Sdk.Models.Common;

/// <summary>
/// Base record for all requests that target a specific EVM chain.
/// </summary>
public abstract record ChainRequest
{
    /// <summary>EVM chain ID (e.g. 1 for Ethereum mainnet).</summary>
    public required int ChainId { get; init; }
}

/// <summary>
/// Base record for paginated requests scoped to a specific chain.
/// </summary>
public abstract record PagedChainRequest : ChainRequest
{
    /// <summary>Maximum number of records to return. Default: 250, max: 1000.</summary>
    public int? Limit { get; init; }

    /// <summary>Opaque pagination cursor from the previous response.</summary>
    public string? Cursor { get; init; }
}

/// <summary>
/// Base record for requests that support block-range and timestamp-range filtering.
/// </summary>
public abstract record BlockRangeRequest : PagedChainRequest
{
    public long? FromBlock { get; init; }
    public long? ToBlock { get; init; }
    public DateTimeOffset? FromTimestamp { get; init; }
    public DateTimeOffset? ToTimestamp { get; init; }
}
