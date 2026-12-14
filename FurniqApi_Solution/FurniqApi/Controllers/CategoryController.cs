using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly FurniqContext _db;

    public CategoryController(FurniqContext db) => _db = db;

    /// <summary>All categories in display order (menu / category tiles). ?includeInactive=true for the admin.</summary>
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll([FromQuery] bool includeInactive = false)
    {
        return await _db.Categories.AsNoTracking()
            .Where(c => includeInactive || c.IsActive == true)
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            .ToCategoryDto(_db)
            .ToListAsync();
    }

    /// <summary>Featured categories for the home page.</summary>
    [HttpGet("featured")]
    public async Task<ActionResult<List<CategoryDto>>> GetFeatured()
    {
        return await _db.Categories.AsNoTracking()
            .Where(c => c.IsActive == true && c.IsFeatured == true)
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            .ToCategoryDto(_db)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await _db.Categories.AsNoTracking().Where(c => c.Id == id).ToCategoryDto(_db).FirstOrDefaultAsync();
        if (category == null) return NotFound(new { message = "Category not found." });
        return category;
    }

    /// <summary>Products of a category (same filters / sorting / paging as api/Product).</summary>
    [HttpGet("{id:int}/products")]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts(int id, [FromQuery] ProductQueryParams query)
    {
        var name = await _db.Categories.AsNoTracking().Where(c => c.Id == id).Select(c => c.Name).FirstOrDefaultAsync();
        if (name == null) return NotFound(new { message = "Category not found." });

        query.Category = name;
        return await ProductQueries.SearchAsync(_db, query);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(AddCategoryDto dto)
    {
        var name = dto.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.Name == name))
            return Conflict(new { message = "A category with this name already exists." });

        var category = new Category
        {
            Name = name,
            Description = dto.Description?.Trim(),
            ImgUrl = dto.ImgUrl?.Trim(),
            IsActive = dto.IsActive,
            IsFeatured = dto.IsFeatured,
            DisplayOrder = dto.DisplayOrder,
            CreatedAt = DateTime.Now
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        var result = await _db.Categories.AsNoTracking().Where(c => c.Id == category.Id).ToCategoryDto(_db).FirstAsync();
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoryDto>> Update(int id, UpdateCategoryDto dto)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound(new { message = "Category not found." });

        if (dto.Name != null)
        {
            var newName = dto.Name.Trim();
            if (await _db.Categories.AnyAsync(c => c.Name == newName && c.Id != id))
                return Conflict(new { message = "A category with this name already exists." });

            // products reference the category by NAME, so they must follow the rename
            if (newName != category.Name)
            {
                var oldName = category.Name;
                var products = await _db.Products.Where(p => p.Category == oldName).ToListAsync();
                foreach (var p in products) p.Category = newName;
                category.Name = newName;
            }
        }

        if (dto.Description != null) category.Description = dto.Description.Trim();
        if (dto.ImgUrl != null) category.ImgUrl = dto.ImgUrl.Trim();
        if (dto.IsActive.HasValue) category.IsActive = dto.IsActive.Value;
        if (dto.IsFeatured.HasValue) category.IsFeatured = dto.IsFeatured.Value;
        if (dto.DisplayOrder.HasValue) category.DisplayOrder = dto.DisplayOrder.Value;

        await _db.SaveChangesAsync();

        return await _db.Categories.AsNoTracking().Where(c => c.Id == id).ToCategoryDto(_db).FirstAsync();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound(new { message = "Category not found." });

        var name = category.Name;
        if (await _db.Products.AnyAsync(p => p.Category == name))
            return Conflict(new { message = "This category still has products. Move or delete them first (or just deactivate the category)." });

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
