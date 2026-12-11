namespace Franchises.Api.DTOs;

public record TopStockProductResponse(
    int BranchId,
    string BranchName,
    int ProductId,
    string ProductName,
    int Stock);
