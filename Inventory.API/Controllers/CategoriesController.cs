using Inventory.API.Data;
using Inventory.API.DTOs.Categories;
using Inventory.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;

[ApiController, Route("api/categories"), Authorize]
public sealed class CategoriesController(ApplicationDbContext dbContext) : TenantControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetAll()
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        return Ok(await dbContext.Categories.AsNoTracking().Where(category => category.CompanyId == companyId)
            .Select(category => new CategoryResponse(category.Id, category.Name, category.Description, category.CreatedDate)).ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        var category = new Category { Name = request.Name.Trim(), Description = request.Description.Trim(), CompanyId = companyId };
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, ToResponse(category));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryResponse>> GetById(int id)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        var category = await dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId);
        return category is null ? NotFound(new { error = "Category not found." }) : Ok(ToResponse(category));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryRequest request)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        var category = await dbContext.Categories.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId);
        if (category is null) return NotFound(new { error = "Category not found." });
        category.Name = request.Name.Trim();
        category.Description = request.Description.Trim();
        await dbContext.SaveChangesAsync();
        return Ok(ToResponse(category));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!TryGetCompanyId(out var companyId)) return MissingCompanyClaim();
        var category = await dbContext.Categories.FirstOrDefaultAsync(item => item.Id == id && item.CompanyId == companyId);
        if (category is null) return NotFound(new { error = "Category not found." });
        if (await dbContext.Products.AnyAsync(product => product.CategoryId == id && product.CompanyId == companyId))
            return Conflict(new { error = "Category cannot be deleted while products exist." });
        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    private static CategoryResponse ToResponse(Category category) =>
        new(category.Id, category.Name, category.Description, category.CreatedDate);
}