using Franchises.Api.Data;
using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Franchises.Api.Services;

namespace Franchises.Tests;

public class ReportServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();

    [Fact]
    public async Task GetTopStockProductsAsync_ReturnsHighestStockProductPerBranch()
    {
        using var context = _database.CreateContext();
        var franchise = await new FranchiseService(context)
            .CreateAsync(new CreateFranchiseRequest { Name = "Burger House" });
        var north = await CreateBranchWithProductsAsync(context, franchise.Id, "North",
            ("Fries", 5), ("Cheeseburger", 40), ("Soda", 12));
        var south = await CreateBranchWithProductsAsync(context, franchise.Id, "South",
            ("Nuggets", 8));
        await CreateBranchWithProductsAsync(context, franchise.Id, "Empty");

        var result = await new ReportService(context).GetTopStockProductsAsync(franchise.Id);

        // The branch without products is not part of the report.
        Assert.Collection(result,
            first =>
            {
                Assert.Equal(north, first.BranchId);
                Assert.Equal("Cheeseburger", first.ProductName);
                Assert.Equal(40, first.Stock);
            },
            second =>
            {
                Assert.Equal(south, second.BranchId);
                Assert.Equal("Nuggets", second.ProductName);
            });
    }

    [Fact]
    public async Task GetTopStockProductsAsync_WhenFranchiseDoesNotExist_ThrowsNotFound()
    {
        using var context = _database.CreateContext();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            new ReportService(context).GetTopStockProductsAsync(999));
    }

    private static async Task<int> CreateBranchWithProductsAsync(
        AppDbContext context, int franchiseId, string branchName, params (string Name, int Stock)[] products)
    {
        var branch = await new BranchService(context)
            .CreateAsync(franchiseId, new CreateBranchRequest { Name = branchName });

        var productService = new ProductService(context);
        foreach (var (name, stock) in products)
        {
            await productService.CreateAsync(branch.Id, new CreateProductRequest { Name = name, Stock = stock });
        }

        return branch.Id;
    }

    public void Dispose() => _database.Dispose();
}
