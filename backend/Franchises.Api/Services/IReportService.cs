using Franchises.Api.DTOs;

namespace Franchises.Api.Services;

public interface IReportService
{
    /// <summary>
    /// Returns, for each branch of the franchise, the product with the highest stock.
    /// Branches without products are not included.
    /// </summary>
    Task<IReadOnlyList<TopStockProductResponse>> GetTopStockProductsAsync(int franchiseId);
}
