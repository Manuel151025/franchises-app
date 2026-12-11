using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Franchises.Api.Services;

namespace Franchises.Tests;

public class FranchiseServiceTests : IDisposable
{
    private readonly TestDatabase _database = new();

    [Fact]
    public async Task CreateAsync_WithValidName_SavesTrimmedName()
    {
        // Arrange
        using var context = _database.CreateContext();
        var service = new FranchiseService(context);

        // Act
        var result = await service.CreateAsync(new CreateFranchiseRequest { Name = "  Burger House  " });

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal("Burger House", result.Name);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicatedNameIgnoringCase_ThrowsConflict()
    {
        using var context = _database.CreateContext();
        var service = new FranchiseService(context);
        await service.CreateAsync(new CreateFranchiseRequest { Name = "Burger House" });

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new CreateFranchiseRequest { Name = "burger house" }));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsFranchisesOrderedByName()
    {
        using var context = _database.CreateContext();
        var service = new FranchiseService(context);
        await service.CreateAsync(new CreateFranchiseRequest { Name = "Zeta Pizza" });
        await service.CreateAsync(new CreateFranchiseRequest { Name = "Alpha Coffee" });

        var result = await service.GetAllAsync();

        Assert.Collection(result,
            first => Assert.Equal("Alpha Coffee", first.Name),
            second => Assert.Equal("Zeta Pizza", second.Name));
    }

    [Fact]
    public async Task GetByIdAsync_WhenFranchiseDoesNotExist_ThrowsNotFound()
    {
        using var context = _database.CreateContext();
        var service = new FranchiseService(context);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(999));
    }

    public void Dispose() => _database.Dispose();
}
