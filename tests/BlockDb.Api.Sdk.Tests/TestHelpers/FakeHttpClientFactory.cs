namespace BlockDb.Api.Sdk.Tests.TestHelpers;

/// <summary>
/// A fake <see cref="IHttpClientFactory"/> for unit tests that returns
/// a single pre-configured <see cref="HttpClient"/>.
/// </summary>
internal sealed class FakeHttpClientFactory : IHttpClientFactory
{
    private readonly HttpClient _client;

    public FakeHttpClientFactory(HttpMessageHandler handler, string? baseAddress = null)
    {
        _client = new HttpClient(handler);
        if (baseAddress is not null)
            _client.BaseAddress = new Uri(baseAddress);
    }

    public HttpClient CreateClient(string name) => _client;
}
