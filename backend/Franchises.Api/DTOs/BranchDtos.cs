using System.ComponentModel.DataAnnotations;
using Franchises.Api.Models;

namespace Franchises.Api.DTOs;

public class CreateBranchRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(FieldLimits.NameMaxLength, ErrorMessage = "Name must not exceed {1} characters.")]
    public string Name { get; set; } = string.Empty;
}

public record BranchResponse(int Id, int FranchiseId, string Name);
