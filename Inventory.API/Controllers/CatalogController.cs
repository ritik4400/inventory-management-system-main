using Inventory.API.Data;
using Inventory.API.DTOs.Products;
using Inventory.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;

[ApiController, Route("api/catalog/{companyId:int}/products")]
public sealed class CatalogController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CatalogProductResponse>>> GetAll(int companyId)
    {
        var products = await dbContext.Products.AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Company)
            .Where(product => product.CompanyId == companyId)
            .ToListAsync();
        return Ok(products.Select(ToResponse));
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<CatalogProductResponse>>> Search(int companyId, [FromQuery] string? name)
    {
        var query = dbContext.Products.AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Company)
            .Where(product => product.CompanyId == companyId);
        if (!string.IsNullOrWhiteSpace(name)) query = query.Where(product => product.Name.Contains(name.Trim()));
        return Ok((await query.ToListAsync()).Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogProductResponse>> GetById(int companyId, int id)
    {
        var product = await dbContext.Products.AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Company)
            .FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId);
        return product is null ? NotFound(new { error = "Product not found." }) : Ok(ToResponse(product));
    }

    private static CatalogProductResponse ToResponse(Product product) =>
        new(product.Id, product.Name, product.Quantity, product.Price, product.MRP, product.ImageUrl, product.CategoryId,
            product.Category?.Name ?? string.Empty, product.Company.Name, product.MRP - product.Price,
            Math.Round((product.MRP - product.Price) / product.MRP * 100m, 2, MidpointRounding.AwayFromZero),
            product.Quantity > 0 ? "In Stock" : "Out of Stock", product.CreatedDate, product.UpdatedDate);
}
