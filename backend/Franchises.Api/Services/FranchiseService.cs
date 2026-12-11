using Franchises.Api.Data;
using Franchises.Api.DTOs;
using Franchises.Api.Errors;
using Franchises.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Franchises.Api.Services;

public class FranchiseService : IFranchiseService
{
    private readonly AppDbContext _db;

    public FranchiseService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<FranchiseResponse>> GetAllAsync()
    {
        return await _db.Franchises
            .AsNoTracking()
            .OrderBy(f => f.Name)
            .Select(f => new FranchiseResponse(f.Id, f.Name))
            .ToListAsync();
    }

    public async Task<FranchiseResponse> GetByIdAsync(int id)
    {
        var franchise = await _db.Franchises
            .AsNoTracking()
            .Where(f => f.Id == id)
            .Select(f => new FranchiseResponse(f.Id, f.Name))
            .FirstOrDefaultAsync();

        return franchise ?? throw new NotFoundException($"Franchise with id {id} was not found.");
    }

    public async Task<FranchiseResponse> CreateAsync(CreateFranchiseRequest request)
    {
        var name = request.Name.Trim();
        var normalizedName = name.ToLowerInvariant();

        var nameTaken = await _db.Franchises.AnyAsync(f => f.Name.ToLower() == normalizedName);
        if (nameTaken)
        {
            throw new ConflictException($"A franchise named '{name}' already exists.");
        }

        var franchise = new Franchise { Name = name };
        _db.Franchises.Add(franchise);
        await _db.SaveChangesAsync();

        return new FranchiseResponse(franchise.Id, franchise.Name);
    }
}
