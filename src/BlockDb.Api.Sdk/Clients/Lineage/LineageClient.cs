using BlockDb.Api.Sdk.Http;
using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Lineage;

namespace BlockDb.Api.Sdk.Clients.Lineage;

internal sealed class LineageClient(BlockDbHttpClient http) : ILineageClient
{
    private readonly BlockDbHttpClient _http = http;

    public Task<PagedResponse<LineageGenesis>> GetGenesisAsync(
        GetLineageGenesisRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetLineageGenesisRequest, PagedResponse<LineageGenesis>>(
            "/v1/evm/lineage/genesis", request, cancellationToken);

    public Task<LineageParentsResponse> GetParentsAsync(
        GetLineageParentsRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetLineageParentsRequest, LineageParentsResponse>(
            "/v1/evm/lineage/parents", request, cancellationToken);

    public Task<LineageRecordResponse> GetRecordAsync(
        GetLineageRecordRequest request, CancellationToken cancellationToken = default) =>
        _http.PostAsync<GetLineageRecordRequest, LineageRecordResponse>(
            "/v1/evm/lineage/record", request, cancellationToken);
}
