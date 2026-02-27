using System.Text.Json;
using System.Text.Json.Serialization;

namespace BlockDb.Api.Sdk.Models.Common;

/// <summary>Metadata envelope returned by every BlockDB API response.</summary>
public sealed record ResponseMeta
{
    public int? ChainId { get; init; }

    /// <summary>Additional metadata fields returned by the endpoint (varies per endpoint).</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; init; }
}
