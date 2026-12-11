using Franchises.Api.Data;
using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Franchises.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Franchises.Api.Services;

public class BranchService : IBranchService
{
    private readonly AppDbContext _db;

    public BranchService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<BranchResponse>> GetByFranchiseAsync(int franchiseId)
    {
        await EnsureFranchiseExistsAsync(franchiseId);

        return await _db.Branches
            .AsNoTracking()
            .Where(b => b.FranchiseId == franchiseId)
            .OrderBy(b => b.Name)
            .Select(b => new BranchResponse(b.Id, b.FranchiseId, b.Name))
            .ToListAsync();
    }

    public async Task<BranchResponse> GetByIdAsync(int id)
    {
        var branch = await _db.Branches
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BranchResponse(b.Id, b.FranchiseId, b.Name))
            .FirstOrDefaultAsync();

        return branch ?? throw new NotFoundException($"Branch with id {id} was not found.");
    }

    public async Task<BranchResponse> CreateAsync(int franchiseId, CreateBranchRequest request)
    {
        await EnsureFranchiseExistsAsync(franchiseId);

        var name = request.Name.Trim();
        var normalizedName = name.ToLowerInvariant();

        var nameTaken = await _db.Branches.AnyAsync(b =>
            b.FranchiseId == franchiseId && b.Name.ToLower() == normalizedName);
        if (nameTaken)
        {
            throw new ConflictException($"A branch named '{name}' already exists in this franchise.");
        }

        var branch = new Branch { FranchiseId = franchiseId, Name = name };
        _db.Branches.Add(branch);
        await _db.SaveChangesAsync();

        return new BranchResponse(branch.Id, branch.FranchiseId, branch.Name);
    }

    private async Task EnsureFranchiseExistsAsync(int franchiseId)
    {
        var exists = await _db.Franchises.AnyAsync(f => f.Id == franchiseId);
        if (!exists)
        {
            throw new NotFoundException($"Franchise with id {franchiseId} was not found.");
        }
    }
}
