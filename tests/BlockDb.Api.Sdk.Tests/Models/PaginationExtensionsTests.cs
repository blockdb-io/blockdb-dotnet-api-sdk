using BlockDb.Api.Sdk.Models.Common;
using BlockDb.Api.Sdk.Tests.TestHelpers;

namespace BlockDb.Api.Sdk.Tests.Models;

public sealed class PaginationExtensionsTests
{
    private sealed record TestItem(int Id);

    // Minimal concrete request — inherits ChainId, Limit, Cursor from PagedChainRequest
    private sealed record TestRequest : PagedChainRequest;

    private static TestRequest DefaultRequest() => new() { ChainId = 1 };

    private static PagedResponse<TestItem> Page(TestItem[] items, string? cursor) =>
        new() { Data = items, Cursor = cursor, Count = items.Length };

    [Fact]
    public async Task GetAllItemsAsync_SinglePage_YieldsAllItems()
    {
        var items = new[] { new TestItem(1), new TestItem(2), new TestItem(3) };

        var result = await PaginationExtensions
            .GetAllItemsAsync<TestRequest, TestItem>(
                DefaultRequest(),
                (_, _) => Task.FromResult(Page(items, cursor: null)))
            .ToListAsync();

        Assert.Equal(3, result.Count);
        Assert.Equal([1, 2, 3], result.Select(i => i.Id));
    }

    [Fact]
    public async Task GetAllItemsAsync_MultiplePages_YieldsAllItemsInOrder()
    {
        var pages = new Queue<PagedResponse<TestItem>>([
            Page([new(1), new(2)], cursor: "cursor-2"),
            Page([new(3), new(4)], cursor: "cursor-3"),
            Page([new(5)],         cursor: null)
        ]);

        var result = await PaginationExtensions
            .GetAllItemsAsync<TestRequest, TestItem>(
                DefaultRequest(),
                (_, _) => Task.FromResult(pages.Dequeue()))
            .ToListAsync();

        Assert.Equal(5, result.Count);
        Assert.Equal([1, 2, 3, 4, 5], result.Select(i => i.Id));
    }

    [Fact]
    public async Task GetAllItemsAsync_EmptyResponse_YieldsNothing()
    {
        var result = await PaginationExtensions
            .GetAllItemsAsync<TestRequest, TestItem>(
                DefaultRequest(),
                (_, _) => Task.FromResult(Page([], cursor: null)))
            .ToListAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllItemsAsync_PassesCursorToNextRequest()
    {
        var capturedCursors = new List<string?>();

        var pages = new Queue<PagedResponse<TestItem>>([
            Page([new(1)], cursor: "page-2"),
            Page([new(2)], cursor: null)
        ]);

        await PaginationExtensions
            .GetAllItemsAsync<TestRequest, TestItem>(
                DefaultRequest(),
                (req, _) =>
                {
                    capturedCursors.Add(req.Cursor);
                    return Task.FromResult(pages.Dequeue());
                })
            .ToListAsync();

        Assert.Equal(2, capturedCursors.Count);
        Assert.Null(capturedCursors[0]);       // First page: no cursor
        Assert.Equal("page-2", capturedCursors[1]); // Second page: cursor from first response
    }
}
