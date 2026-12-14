using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewController : ControllerBase
{
    private readonly FurniqContext _db;

    public ReviewController(FurniqContext db) => _db = db;

    /// <summary>Reviews of a product. ?sort=newest (default) | highest | lowest</summary>
    [HttpGet("product/{productId:int}")]
    public async Task<ActionResult<List<ReviewDto>>> GetByProduct(int productId, [FromQuery] string? sort)
    {
        IQueryable<Review> query = _db.Reviews.AsNoTracking().Where(r => r.ProductId == productId);

        var ordered = (sort ?? "").Trim().ToLowerInvariant() switch
        {
            "highest" => query.OrderByDescending(r => r.Rating).ThenByDescending(r => r.CreatedAt),
            "lowest" => query.OrderBy(r => r.Rating).ThenByDescending(r => r.CreatedAt),
            _ => query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
        };

        return await ordered.ToReviewDto().ToListAsync();
    }

    /// <summary>Reviews written by one user.</summary>
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<ReviewDto>>> GetByUser(int userId)
    {
        return await _db.Reviews.AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .ToReviewDto().ToListAsync();
    }

    /// <summary>Latest reviews of the whole shop (home page). ?count=6</summary>
    [HttpGet("latest")]
    public async Task<ActionResult<List<ReviewDto>>> GetLatest([FromQuery] int count = 6)
    {
        count = Math.Clamp(count, 1, 50);
        return await _db.Reviews.AsNoTracking()
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .Take(count)
            .ToReviewDto().ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReviewDto>> GetById(int id)
    {
        var review = await _db.Reviews.AsNoTracking().Where(r => r.Id == id).ToReviewDto().FirstOrDefaultAsync();
        if (review == null) return NotFound(new { message = "Review not found." });
        return review;
    }

    /// <summary>One review per user and product.</summary>
    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(AddReviewDto dto)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == dto.UserId)) return BadRequest(new { message = "User not found." });
        if (!await _db.Products.AnyAsync(p => p.Id == dto.ProductId)) return BadRequest(new { message = "Product not found." });

        if (await _db.Reviews.AnyAsync(r => r.UserId == dto.UserId && r.ProductId == dto.ProductId))
            return Conflict(new { message = "You have already reviewed this product. Edit the existing review instead." });

        var review = new Review
        {
            UserId = dto.UserId,
            ProductId = dto.ProductId,
            Rating = dto.Rating,
            Comment = dto.Comment?.Trim(),
            CreatedAt = DateTime.Now
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        var result = await _db.Reviews.AsNoTracking().Where(r => r.Id == review.Id).ToReviewDto().FirstAsync();
        return CreatedAtAction(nameof(GetById), new { id = review.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReviewDto>> Update(int id, UpdateReviewDto dto)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return NotFound(new { message = "Review not found." });

        if (dto.Rating.HasValue) review.Rating = dto.Rating.Value;
        if (dto.Comment != null) review.Comment = dto.Comment.Trim();

        await _db.SaveChangesAsync();
        return await _db.Reviews.AsNoTracking().Where(r => r.Id == id).ToReviewDto().FirstAsync();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return NotFound(new { message = "Review not found." });

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
