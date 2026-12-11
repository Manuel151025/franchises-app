using Franchises.Api.DTOs;
using Franchises.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchises.Api.Controllers;

[ApiController]
[Route("api/franchises")]
[Produces("application/json")]
public class FranchisesController : ControllerBase
{
    private readonly IFranchiseService _franchiseService;

    public FranchisesController(IFranchiseService franchiseService)
    {
        _franchiseService = franchiseService;
    }

    /// <summary>Lists all franchises ordered by name.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FranchiseResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FranchiseResponse>>> GetAll()
    {
        return Ok(await _franchiseService.GetAllAsync());
    }

    /// <summary>Gets a single franchise by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(FranchiseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FranchiseResponse>> GetById(int id)
    {
        return Ok(await _franchiseService.GetByIdAsync(id));
    }

    /// <summary>Creates a new franchise. The name must be unique.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(FranchiseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FranchiseResponse>> Create(CreateFranchiseRequest request)
    {
        var created = await _franchiseService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
