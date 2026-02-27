using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Verification;

namespace BlockDb.Api.Sdk.Clients.Verification;

/// <summary>Client for on-chain cryptographic verification endpoints.</summary>
public interface IVerificationClient
{
    /// <summary>Verify a block's transaction receipt root against BlockDB-computed data.</summary>
    Task<PagedResponse<ReceiptRootVerification>> VerifyReceiptRootAsync(
        VerifyReceiptRootRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Verify a block's logs bloom filter against a provided set of logs.</summary>
    Task<PagedResponse<LogsBloomVerification>> VerifyLogsBloomAsync(
        VerifyLogsBloomRequest request,
        CancellationToken cancellationToken = default);
}
