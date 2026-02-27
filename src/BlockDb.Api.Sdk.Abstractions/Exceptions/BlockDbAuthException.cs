namespace BlockDb.Api.Sdk.Exceptions;

/// <summary>Thrown when OAuth token acquisition or refresh fails.</summary>
public sealed class BlockDbAuthException : BlockDbException
{
    public BlockDbAuthException(string message) : base(message) { }
    public BlockDbAuthException(string message, Exception inner) : base(message, inner) { }
}
