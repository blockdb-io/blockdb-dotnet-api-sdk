using System.Net;
using BlockDb.Api.Sdk.Exceptions;

namespace BlockDb.Api.Sdk.Tests.Exceptions;

public sealed class BlockDbApiExceptionTests
{
    [Fact]
    public void Constructor_SetsStatusCode()
    {
        var ex = new BlockDbApiException(HttpStatusCode.NotFound, null, null);

        Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
    }

    [Fact]
    public void Constructor_SetsAllErrorProperties()
    {
        var ex = new BlockDbApiException(
            HttpStatusCode.BadRequest,
            "INVALID_REQUEST",
            "The chain_id field is required.",
            "See https://docs.blockdb.io/api-reference");

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Equal("INVALID_REQUEST", ex.ErrorCode);
        Assert.Equal("The chain_id field is required.", ex.ErrorMessage);
        Assert.Equal("See https://docs.blockdb.io/api-reference", ex.ErrorDetails);
    }

    [Fact]
    public void Message_IncludesStatusCodeAndErrorCodeAndMessage()
    {
        var ex = new BlockDbApiException(HttpStatusCode.Unauthorized, "UNAUTHORIZED", "Token expired");

        Assert.Contains("401", ex.Message);
        Assert.Contains("UNAUTHORIZED", ex.Message);
        Assert.Contains("Token expired", ex.Message);
    }

    [Fact]
    public void Message_WithoutErrorCode_ContainsOnlyStatusCode()
    {
        var ex = new BlockDbApiException(HttpStatusCode.InternalServerError, null, null);

        Assert.Contains("500", ex.Message);
        Assert.DoesNotContain("[", ex.Message);
    }

    [Fact]
    public void IsBlockDbException_BecauseItInheritsFromIt()
    {
        var ex = new BlockDbApiException(HttpStatusCode.Forbidden, null, null);

        Assert.IsAssignableFrom<BlockDbException>(ex);
    }
}
