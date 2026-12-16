using System.ComponentModel.DataAnnotations;

namespace Inventory.API.DTOs.Categories;

public sealed class CategoryRequest
{
    [Required, MaxLength(100), RegularExpression(@".*\S.*")] public string Name { get; set; } = string.Empty;
    [MaxLength(500)] public string Description { get; set; } = string.Empty;
}

public sealed record CategoryResponse(int Id, string Name, string Description, DateTime CreatedDate);