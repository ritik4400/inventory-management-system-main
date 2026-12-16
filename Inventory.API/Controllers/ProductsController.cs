using Inventory.API.Data;
using Inventory.API.DTOs.Products;
using Inventory.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;

[ApiController, Route("api/products"), Authorize]
public sealed class ProductsController(ApplicationDbContext dbContext) : TenantControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll([FromQuery] string? search)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        var query = dbContext.Products.AsNoTracking().Include(product => product.Category)
            .Where(product => product.CompanyId == companyId);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(product => product.Name.Contains(search.Trim()));
        return Ok((await query.ToListAsync()).Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        var product = await dbContext.Products.AsNoTracking().Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId);
        return product is null ? NotFound(new { error = "Product not found." }) : Ok(ToResponse(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        if (request.Price > request.MRP) return BadRequest(new { error = "Price cannot be greater than MRP." });
        var category = await dbContext.Categories.FirstOrDefaultAsync(item => item.Id == request.CategoryId && item.CompanyId == companyId);
        if (category is null) return BadRequest(new { error = "Category does not exist in the current company." });
        var product = new Product { Name = request.Name.Trim(), Quantity = request.Quantity,
            Price = request.Price, MRP = request.MRP, ImageUrl = request.ImageUrl?.Trim(), CategoryId = request.CategoryId,
            CompanyId = companyId };
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
        product.Category = category;
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToResponse(product));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        if (request.Price > request.MRP) return BadRequest(new { error = "Price cannot be greater than MRP." });
        var product = await dbContext.Products.Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId);
        if (product is null) return NotFound(new { error = "Product not found." });
        var category = await dbContext.Categories.FirstOrDefaultAsync(item => item.Id == request.CategoryId && item.CompanyId == companyId);
        if (category is null) return BadRequest(new { error = "Category does not exist in the current company." });
        product.Name = request.Name.Trim();
        product.Quantity = request.Quantity;
        product.Price = request.Price;
        product.MRP = request.MRP;
        product.ImageUrl = request.ImageUrl?.Trim();
        product.CategoryId = request.CategoryId;
        product.Category = category;
        product.UpdatedDate = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();
        await dbContext.Entry(product).Reference(item => item.Category).LoadAsync();
        return Ok(ToResponse(product));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        var product = await dbContext.Products.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId);
        if (product is null) return NotFound(new { error = "Product not found." });
        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    internal static ProductResponse ToResponse(Product product) =>
        new(product.Id, product.Name, product.Quantity, product.Price, product.MRP, product.ImageUrl, product.CategoryId,
            product.Category?.Name ?? string.Empty, product.MRP - product.Price,
            Math.Round((product.MRP - product.Price) / product.MRP * 100m, 2, MidpointRounding.AwayFromZero),
            product.CreatedDate, product.UpdatedDate);
}