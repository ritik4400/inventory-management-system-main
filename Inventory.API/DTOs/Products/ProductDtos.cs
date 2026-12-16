using System.ComponentModel.DataAnnotations;

namespace Inventory.API.DTOs.Products;

public sealed class ProductRequest
{
    [Required, MaxLength(200), RegularExpression(@".*\S.*")] public string Name { get; set; } = string.Empty;
    [Range(0, int.MaxValue)] public int Quantity { get; set; }
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")] public decimal Price { get; set; }
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")] public decimal MRP { get; set; }
    [Range(1, int.MaxValue)] public int CategoryId { get; set; }
    [MaxLength(2000)] public string? ImageUrl { get; set; }
}

public sealed record ProductResponse(int Id, string Name, int Quantity, decimal Price, decimal MRP,
    string? ImageUrl, int CategoryId, string CategoryName, decimal DiscountAmount,
    decimal DiscountPercentage, DateTime CreatedDate, DateTime UpdatedDate);