using Franchises.Api.DTOs;
using Franchises.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchises.Api.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>Lists the products of a branch ordered by name.</summary>
    [HttpGet("branches/{branchId:int}/products")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetByBranch(int branchId)
    {
        return Ok(await _productService.GetByBranchAsync(branchId));
    }

    /// <summary>Gets a single product by id.</summary>
    [HttpGet("products/{id:int}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        return Ok(await _productService.GetByIdAsync(id));
    }

    /// <summary>Creates a product inside a branch. The name must be unique within the branch.</summary>
    [HttpPost("branches/{branchId:int}/products")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductResponse>> Create(int branchId, CreateProductRequest request)
    {
        var created = await _productService.CreateAsync(branchId, request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Updates only the stock of a product (partial update).</summary>
    [HttpPatch("products/{id:int}/stock")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> UpdateStock(int id, UpdateStockRequest request)
    {
        return Ok(await _productService.UpdateStockAsync(id, request));
    }
}
