using Franchises.Api.DTOs;
using Franchises.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchises.Api.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>Returns the product with the highest stock in each branch of a franchise.</summary>
    [HttpGet("franchises/{franchiseId:int}/top-stock-products")]
    [ProducesResponseType(typeof(IReadOnlyList<TopStockProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<TopStockProductResponse>>> GetTopStockProducts(int franchiseId)
    {
        return Ok(await _reportService.GetTopStockProductsAsync(franchiseId));
    }
}
