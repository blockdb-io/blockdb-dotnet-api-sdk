namespace BlockDb.Api.Sdk;

/// <summary>Named <see cref="System.Net.Http.HttpClient"/> registration keys used by the SDK.</summary>
internal static class BlockDbHttpClientNames
{
    /// <summary>HTTP client for the BlockDB data API (<c>api.blockdb.io</c>).</summary>
    public const string Api = "BlockDb.Api";

    /// <summary>HTTP client for the BlockDB authentication service (<c>user.blockdb.io</c>).</summary>
    public const string Auth = "BlockDb.Auth";
}
