namespace Inventory.API.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal MRP { get; set; }

    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }

    public int CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

    public Category? Category { get; set; }
}
