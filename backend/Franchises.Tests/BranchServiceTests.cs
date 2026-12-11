using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Franchises.Api.Services;

namespace Franchises.Tests;

public class BranchServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();

    [Fact]
    public async Task CreateAsync_WhenFranchiseDoesNotExist_ThrowsNotFound()
    {
        using var context = _database.CreateContext();
        var service = new BranchService(context);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateAsync(999, new CreateBranchRequest { Name = "Downtown" }));
    }

    [Fact]
    public async Task CreateAsync_SameNameInDifferentFranchises_IsAllowed()
    {
        using var context = _database.CreateContext();
        var franchises = new FranchiseService(context);
        var branches = new BranchService(context);
        var first = await franchises.CreateAsync(new CreateFranchiseRequest { Name = "Burger House" });
        var second = await franchises.CreateAsync(new CreateFranchiseRequest { Name = "Pizza Place" });

        var branchA = await branches.CreateAsync(first.Id, new CreateBranchRequest { Name = "Downtown" });
        var branchB = await branches.CreateAsync(second.Id, new CreateBranchRequest { Name = "Downtown" });

        Assert.NotEqual(branchA.Id, branchB.Id);
    }

    [Fact]
    public async Task CreateAsync_DuplicatedNameInSameFranchise_ThrowsConflict()
    {
        using var context = _database.CreateContext();
        var franchise = await new FranchiseService(context)
            .CreateAsync(new CreateFranchiseRequest { Name = "Burger House" });
        var service = new BranchService(context);
        await service.CreateAsync(franchise.Id, new CreateBranchRequest { Name = "Downtown" });

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(franchise.Id, new CreateBranchRequest { Name = "DOWNTOWN" }));
    }

    [Fact]
    public async Task GetByFranchiseAsync_ReturnsOnlyBranchesOfThatFranchise()
    {
        using var context = _database.CreateContext();
        var franchises = new FranchiseService(context);
        var service = new BranchService(context);
        var first = await franchises.CreateAsync(new CreateFranchiseRequest { Name = "Burger House" });
        var second = await franchises.CreateAsync(new CreateFranchiseRequest { Name = "Pizza Place" });
        await service.CreateAsync(first.Id, new CreateBranchRequest { Name = "North" });
        await service.CreateAsync(second.Id, new CreateBranchRequest { Name = "South" });

        var result = await service.GetByFranchiseAsync(first.Id);

        var branch = Assert.Single(result);
        Assert.Equal("North", branch.Name);
    }

    public void Dispose() => _database.Dispose();
}
