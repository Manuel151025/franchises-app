using Franchises.Api.Data;
using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Franchises.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Franchises.Api.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProductResponse>> GetByBranchAsync(int branchId)
    {
        await EnsureBranchExistsAsync(branchId);

        return await _db.Products
            .AsNoTracking()
            .Where(p => p.BranchId == branchId)
            .OrderBy(p => p.Name)
            .Select(p => new ProductResponse(p.Id, p.BranchId, p.Name, p.Stock))
            .ToListAsync();
    }

    public async Task<ProductResponse> GetByIdAsync(int id)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductResponse(p.Id, p.BranchId, p.Name, p.Stock))
            .FirstOrDefaultAsync();

        return product ?? throw new NotFoundException($"Product with id {id} was not found.");
    }

    public async Task<ProductResponse> CreateAsync(int branchId, CreateProductRequest request)
    {
        await EnsureBranchExistsAsync(branchId);

        var name = request.Name.Trim();
        var normalizedName = name.ToLowerInvariant();

        var nameTaken = await _db.Products.AnyAsync(p =>
            p.BranchId == branchId && p.Name.ToLower() == normalizedName);
        if (nameTaken)
        {
            throw new ConflictException($"A product named '{name}' already exists in this branch.");
        }

        // Stock is guaranteed by the [Required] validation on the request.
        var product = new Product { BranchId = branchId, Name = name, Stock = request.Stock!.Value };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return ToResponse(product);
    }

    public async Task<ProductResponse> UpdateStockAsync(int productId, UpdateStockRequest request)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException($"Product with id {productId} was not found.");

        product.Stock = request.Stock!.Value;
        await _db.SaveChangesAsync();

        return ToResponse(product);
    }

    private async Task EnsureBranchExistsAsync(int branchId)
    {
        var exists = await _db.Branches.AnyAsync(b => b.Id == branchId);
        if (!exists)
        {
            throw new NotFoundException($"Branch with id {branchId} was not found.");
        }
    }

    private static ProductResponse ToResponse(Product product) =>
        new(product.Id, product.BranchId, product.Name, product.Stock);
}
