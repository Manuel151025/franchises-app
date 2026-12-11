using Franchises.Api.Data;
using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Franchises.Api.Services;

namespace Franchises.Tests;

public class ProductServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();

    [Fact]
    public async Task CreateAsync_WhenBranchDoesNotExist_ThrowsNotFound()
    {
        using var context = _database.CreateContext();
        var service = new ProductService(context);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateAsync(999, new CreateProductRequest { Name = "Cheeseburger", Stock = 10 }));
    }

    [Fact]
    public async Task UpdateStockAsync_WithValidValue_UpdatesStock()
    {
        using var context = _database.CreateContext();
        var branchId = await CreateBranchAsync(context);
        var service = new ProductService(context);
        var product = await service.CreateAsync(branchId, new CreateProductRequest { Name = "Cheeseburger", Stock = 10 });

        var updated = await service.UpdateStockAsync(product.Id, new UpdateStockRequest { Stock = 25 });

        Assert.Equal(25, updated.Stock);
        Assert.Equal(25, (await service.GetByIdAsync(product.Id)).Stock);
    }

    [Fact]
    public async Task UpdateStockAsync_WhenProductDoesNotExist_ThrowsNotFound()
    {
        using var context = _database.CreateContext();
        var service = new ProductService(context);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateStockAsync(999, new UpdateStockRequest { Stock = 5 }));
    }

    [Fact]
    public async Task CreateAsync_DuplicatedNameInSameBranch_ThrowsConflict()
    {
        using var context = _database.CreateContext();
        var branchId = await CreateBranchAsync(context);
        var service = new ProductService(context);
        await service.CreateAsync(branchId, new CreateProductRequest { Name = "Fries", Stock = 3 });

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(branchId, new CreateProductRequest { Name = "fries", Stock = 1 }));
    }

    private static async Task<int> CreateBranchAsync(AppDbContext context)
    {
        var franchise = await new FranchiseService(context)
            .CreateAsync(new CreateFranchiseRequest { Name = "Burger House" });
        var branch = await new BranchService(context)
            .CreateAsync(franchise.Id, new CreateBranchRequest { Name = "Downtown" });
        return branch.Id;
    }

    public void Dispose() => _database.Dispose();
}
