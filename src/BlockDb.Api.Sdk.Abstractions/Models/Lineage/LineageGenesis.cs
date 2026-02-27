using System.Text.Json;
using System.Text.Json.Serialization;

namespace BlockDb.Api.Sdk.Models.Lineage;

public sealed record LineageGenesis
{
    public string? Dataset { get; init; }

    [JsonPropertyName("_tracing_id")]
    public string? TracingId { get; init; }

    public LineageGenesisData? Genesis { get; init; }
}

public sealed record LineageGenesisData
{
    public IReadOnlyList<JsonElement>? Logs { get; init; }
    public IReadOnlyList<JsonElement>? FunctionResults { get; init; }
}
