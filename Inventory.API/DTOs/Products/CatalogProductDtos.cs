namespace Inventory.API.DTOs.Products;

public sealed record CatalogProductResponse(int Id, string Name, int Quantity, decimal Price, decimal MRP,
    string? ImageUrl, int CategoryId, string CategoryName, string CompanyName, decimal DiscountAmount,
    decimal DiscountPercentage, string StockStatus, DateTime CreatedDate, DateTime UpdatedDate);
