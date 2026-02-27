using System.Net;
using System.Text;

namespace BlockDb.Api.Sdk.Tests.TestHelpers;

/// <summary>
/// A fake <see cref="HttpMessageHandler"/> that returns pre-configured responses for unit testing.
/// Request bodies are eagerly read and stored as strings before the content is disposed.
/// </summary>
internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;
    private readonly List<CapturedRequest> _captured = [];

    /// <summary>All requests captured by this handler (in order), with eagerly-read body text.</summary>
    public IReadOnlyList<CapturedRequest> Requests => _captured;

    public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
        => _handler = handler;

    /// <summary>Returns the given JSON body with an optional status code for every request.</summary>
    public static FakeHttpMessageHandler ReturnJson(string json, HttpStatusCode status = HttpStatusCode.OK)
        => new(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });

    /// <summary>
    /// Dequeues a response per request — useful for multi-step flows (e.g. token then API call).
    /// </summary>
    public static FakeHttpMessageHandler ReturnSequence(
        params (string Json, HttpStatusCode Status)[] responses)
    {
        var queue = new Queue<(string, HttpStatusCode)>(responses);
        return new(_ =>
        {
            var (json, status) = queue.Dequeue();
            return new HttpResponseMessage(status)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        });
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // Read the body eagerly — the caller may dispose the request (and its content) after SendAsync returns.
        var body = request.Content is not null
            ? await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false)
            : null;

        _captured.Add(new CapturedRequest(request, body));
        return _handler(request);
    }
}

/// <summary>A captured HTTP request with its body already read as a string.</summary>
internal sealed record CapturedRequest(HttpRequestMessage Message, string? Body);
