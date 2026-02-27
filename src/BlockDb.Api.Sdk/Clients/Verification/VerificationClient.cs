using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Verification;

namespace BlockDb.Api.Sdk.Clients.Verification;

internal sealed class VerificationClient(BlockDbHttpClient http) : IVerificationClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<ReceiptRootVerification>> VerifyReceiptRootAsync(
        VerifyReceiptRootRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<VerifyReceiptRootRequest, PagedResponse<ReceiptRootVerification>>(
            "/v1/evm/verify/receipt-root", request, cancellationToken);

    public Task<PagedResponse<LogsBloomVerification>> VerifyLogsBloomAsync(
        VerifyLogsBloomRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<VerifyLogsBloomRequest, PagedResponse<LogsBloomVerification>>(
            "/v1/evm/verify/logs-bloom", request, cancellationToken);
}
