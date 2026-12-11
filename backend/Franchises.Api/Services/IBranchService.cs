using Franchises.Api.DTOs;

namespace Franchises.Api.Services;

public interface IBranchService
{
    Task<IReadOnlyList<BranchResponse>> GetByFranchiseAsync(int franchiseId);

    Task<BranchResponse> GetByIdAsync(int id);

    Task<BranchResponse> CreateAsync(int franchiseId, CreateBranchRequest request);
}
