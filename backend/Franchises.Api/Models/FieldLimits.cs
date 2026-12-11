namespace Franchises.Api.Models;

/// <summary>
/// Shared limits used by the database configuration and the request validation,
/// so both layers always agree on the same values.
/// </summary>
public static class FieldLimits
{
    public const int NameMaxLength = 100;
}
