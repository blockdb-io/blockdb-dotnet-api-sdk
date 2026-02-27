using BlockDb.Api.Sdk.Models.Common;

namespace BlockDb.Api.Sdk.Models.Transfers;

public sealed record GetTokenTransfersRequest : BlockRangeRequest
{
    public string? FromAddress { get; init; }
    public string? ToAddress { get; init; }

    /// <summary>Filter by token contract address. Pass <c>null</c> for native transfers.</summary>
    public string? TokenAddress { get; init; }

    /// <summary>
    /// Filter by transfer type.
    /// Values: <c>native_tx</c>, <c>native_internal</c>, <c>erc20</c>, <c>erc721</c>, <c>erc1155</c>.
    /// </summary>
    public string[]? TransferType { get; init; }
}
