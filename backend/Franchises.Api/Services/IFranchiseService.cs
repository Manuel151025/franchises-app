using Franchises.Api.DTOs;

namespace Franchises.Api.Services;

public interface IFranchiseService
{
    Task<IReadOnlyList<FranchiseResponse>> GetAllAsync();

    Task<FranchiseResponse> GetByIdAsync(int id);

    Task<FranchiseResponse> CreateAsync(CreateFranchiseRequest request);
}
