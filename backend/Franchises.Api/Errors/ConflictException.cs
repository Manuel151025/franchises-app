namespace Franchises.Api.Errors;

/// <summary>
/// Thrown when an operation conflicts with existing data (for example, a duplicated name).
/// Translated to HTTP 409.
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
