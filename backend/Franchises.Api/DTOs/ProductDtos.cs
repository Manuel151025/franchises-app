using System.ComponentModel.DataAnnotations;
using Franchises.Api.Models;

namespace Franchises.Api.DTOs;

public class CreateProductRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(FieldLimits.NameMaxLength, ErrorMessage = "Name must not exceed {1} characters.")]
    public string Name { get; set; } = string.Empty;

    // Nullable so a missing value is reported as an error instead of silently becoming 0.
    [Required(ErrorMessage = "Stock is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be zero or greater.")]
    public int? Stock { get; set; }
}

public class UpdateStockRequest
{
    [Required(ErrorMessage = "Stock is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be zero or greater.")]
    public int? Stock { get; set; }
}

public record ProductResponse(int Id, int BranchId, string Name, int Stock);
