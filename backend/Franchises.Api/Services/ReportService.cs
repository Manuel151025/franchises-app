using Franchises.Api.Data;
using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Microsoft.EntityFrameworkCore;

namespace Franchises.Api.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TopStockProductResponse>> GetTopStockProductsAsync(int franchiseId)
    {
        var franchiseExists = await _db.Franchises.AnyAsync(f => f.Id == franchiseId);
        if (!franchiseExists)
        {
            throw new NotFoundException($"Franchise with id {franchiseId} was not found.");
        }

        // A single query (JOIN Products-Branches) brings only the columns we need.
        var products = await _db.Products
            .AsNoTracking()
            .Where(p => p.Branch!.FranchiseId == franchiseId)
            .Select(p => new
            {
                p.BranchId,
                BranchName = p.Branch!.Name,
                ProductId = p.Id,
                ProductName = p.Name,
                p.Stock
            })
            .ToListAsync();

        // Group in memory: for each branch keep the product with the most stock.
        // Ties are resolved alphabetically so the result is always predictable.
        return products
            .GroupBy(p => p.BranchId)
            .Select(group => group
                .OrderByDescending(p => p.Stock)
                .ThenBy(p => p.ProductName)
                .First())
            .OrderBy(p => p.BranchName)
            .Select(p => new TopStockProductResponse(
                p.BranchId,
                p.BranchName,
                p.ProductId,
                p.ProductName,
                p.Stock))
            .ToList();
    }
}
