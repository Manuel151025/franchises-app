using System.ComponentModel.DataAnnotations;
using Franchises.Api.Models;

namespace Franchises.Api.DTOs;

public class CreateFranchiseRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(FieldLimits.NameMaxLength, ErrorMessage = "Name must not exceed {1} characters.")]
    public string Name { get; set; } = string.Empty;
}

public record FranchiseResponse(int Id, string Name);
