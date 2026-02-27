namespace BlockDb.Api.Sdk.Exceptions;

/// <summary>Base class for all BlockDB SDK exceptions.</summary>
public class BlockDbException : Exception
{
    public BlockDbException(string message) : base(message) { }
    public BlockDbException(string message, Exception inner) : base(message, inner) { }
}
