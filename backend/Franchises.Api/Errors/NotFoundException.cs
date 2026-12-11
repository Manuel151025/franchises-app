namespace Franchises.Api.Errors;

/// <summary>
/// Thrown when a requested resource does not exist. Translated to HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
