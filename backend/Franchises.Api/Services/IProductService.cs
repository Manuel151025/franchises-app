using Franchises.Api.DTOs;

namespace Franchises.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetByBranchAsync(int branchId);

    Task<ProductResponse> GetByIdAsync(int id);

    Task<ProductResponse> CreateAsync(int branchId, CreateProductRequest request);

    Task<ProductResponse> UpdateStockAsync(int productId, UpdateStockRequest request);
}
