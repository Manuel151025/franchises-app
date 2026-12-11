using Franchises.Api.DTOs;
using Franchises.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchises.Api.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json")]
public class BranchesController : ControllerBase
{
    private readonly IBranchService _branchService;

    public BranchesController(IBranchService branchService)
    {
        _branchService = branchService;
    }

    /// <summary>Lists the branches of a franchise ordered by name.</summary>
    [HttpGet("franchises/{franchiseId:int}/branches")]
    [ProducesResponseType(typeof(IReadOnlyList<BranchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<BranchResponse>>> GetByFranchise(int franchiseId)
    {
        return Ok(await _branchService.GetByFranchiseAsync(franchiseId));
    }

    /// <summary>Gets a single branch by id.</summary>
    [HttpGet("branches/{id:int}")]
    [ProducesResponseType(typeof(BranchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BranchResponse>> GetById(int id)
    {
        return Ok(await _branchService.GetByIdAsync(id));
    }

    /// <summary>Creates a branch inside a franchise. The name must be unique within the franchise.</summary>
    [HttpPost("franchises/{franchiseId:int}/branches")]
    [ProducesResponseType(typeof(BranchResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BranchResponse>> Create(int franchiseId, CreateBranchRequest request)
    {
        var created = await _branchService.CreateAsync(franchiseId, request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
