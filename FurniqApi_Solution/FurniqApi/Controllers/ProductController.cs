using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly FurniqContext _db;

    public ProductController(FurniqContext db) => _db = db;

    /// <summary>
    /// Product list for the shop. Query string: category, search, minPrice, maxPrice, inStockOnly,
    /// includeInactive, sort (name | name_desc | price_asc | price_desc | newest | rating), page, pageSize.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetAll([FromQuery] ProductQueryParams query)
        => await ProductQueries.SearchAsync(_db, query);

    /// <summary>Product page: product + rating breakdown + latest reviews + related products.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDetailDto>> GetById(int id)
    {
        var product = await GetProductDtoAsync(id);
        if (product == null) return NotFound(new { message = "Product not found." });

        var reviews = await _db.Reviews.AsNoTracking()
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .Take(10)
            .ToReviewDto().ToListAsync();

        var related = await _db.Products.AsNoTracking()
            .Where(p => p.Id != id && p.Active == true && p.Category == product.Category)
            .OrderByDescending(p => p.Reviews.Count()).ThenBy(p => p.Name)
            .Take(4)
            .ToProductDto().ToListAsync();

        return new ProductDetailDto
        {
            Product = product,
            RatingBreakdown = await ProductQueries.RatingBreakdownAsync(_db, id),
            Reviews = reviews,
            RelatedProducts = related
        };
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(AddProductDto dto)
    {
        var category = dto.Category?.Trim();
        if (!string.IsNullOrEmpty(category) && !await _db.Categories.AnyAsync(c => c.Name == category))
            return BadRequest(new { message = $"Unknown category '{category}'." });

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            Category = category,
            ImageUrl = dto.ImageUrl?.Trim(),
            Active = dto.Active,
            CreatedAt = DateTime.Now
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, await GetProductDtoAsync(product.Id));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound(new { message = "Product not found." });

        if (dto.Category != null)
        {
            var category = dto.Category.Trim();
            if (category.Length > 0 && !await _db.Categories.AnyAsync(c => c.Name == category))
                return BadRequest(new { message = $"Unknown category '{category}'." });
            product.Category = category.Length == 0 ? null : category;
        }

        if (dto.Name != null) product.Name = dto.Name.Trim();
        if (dto.Description != null) product.Description = dto.Description.Trim();
        if (dto.Price.HasValue) product.Price = dto.Price.Value;
        if (dto.Stock.HasValue) product.Stock = dto.Stock.Value;
        if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl.Trim();
        if (dto.Active.HasValue) product.Active = dto.Active.Value;

        await _db.SaveChangesAsync();
        return (await GetProductDtoAsync(id))!;
    }

    /// <summary>Sets the stock to an exact number (stock-taking).</summary>
    [HttpPut("{id:int}/stock")]
    public async Task<ActionResult<ProductDto>> SetStock(int id, UpdateStockDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound(new { message = "Product not found." });

        product.Stock = dto.Stock;
        await _db.SaveChangesAsync();
        return (await GetProductDtoAsync(id))!;
    }

    /// <summary>Adds / removes units: { "delta": 10 } or { "delta": -3 }.</summary>
    [HttpPost("{id:int}/stock/adjust")]
    public async Task<ActionResult<ProductDto>> AdjustStock(int id, AdjustStockDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound(new { message = "Product not found." });

        var newStock = product.Stock + dto.Delta;
        if (newStock < 0) return BadRequest(new { message = $"Stock can not go below 0 (current stock: {product.Stock})." });

        product.Stock = newStock;
        await _db.SaveChangesAsync();
        return (await GetProductDtoAsync(id))!;
    }

    /// <summary>Show / hide a product in the shop.</summary>
    [HttpPut("{id:int}/active")]
    public async Task<ActionResult<ProductDto>> SetActive(int id, SetActiveDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound(new { message = "Product not found." });

        product.Active = dto.Active;
        await _db.SaveChangesAsync();
        return (await GetProductDtoAsync(id))!;
    }

    /// <summary>
    /// Products that were never ordered are deleted. If the product appears in orders it is only
    /// deactivated, because deleting it would also delete the order history.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound(new { message = "Product not found." });

        if (await _db.Orders.AnyAsync(o => o.ProductId == id))
        {
            product.Active = false;
            await _db.SaveChangesAsync();
            return Ok(new { deleted = false, message = "The product is part of existing orders, so it was deactivated instead of deleted." });
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return Ok(new { deleted = true, message = "Product deleted." });
    }

    private Task<ProductDto?> GetProductDtoAsync(int id) =>
        _db.Products.AsNoTracking().Where(p => p.Id == id).ToProductDto().FirstOrDefaultAsync();
}
