using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Models.Lineage;

namespace BlockDb.Api.Sdk.Clients.Lineage;

/// <summary>Client for data lineage and provenance tracing.</summary>
public interface ILineageClient
{
    /// <summary>Trace a record back to its genesis (originating log/function-result events).</summary>
    Task<PagedResponse<LineageGenesis>> GetGenesisAsync(
        GetLineageGenesisRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve direct or recursive parent records of a given tracing ID.</summary>
    Task<LineageParentsResponse> GetParentsAsync(
        GetLineageParentsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieve the full raw record for a given tracing ID.</summary>
    Task<LineageRecordResponse> GetRecordAsync(
        GetLineageRecordRequest request,
        CancellationToken cancellationToken = default);
}
