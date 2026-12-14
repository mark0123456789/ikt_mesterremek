using Microsoft.EntityFrameworkCore;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Helpers;

/// <summary>Query logic shared by several controllers.</summary>
public static class ProductQueries
{
    /// <summary>Filtered + sorted + paged product list (used by api/Product and api/Category/{id}/products).</summary>
    public static async Task<PagedResult<ProductDto>> SearchAsync(FurniqContext db, ProductQueryParams q)
    {
        IQueryable<Product> query = db.Products.AsNoTracking();

        if (!q.IncludeInactive) query = query.Where(p => p.Active == true);

        if (!string.IsNullOrWhiteSpace(q.Category))
        {
            var category = q.Category.Trim();
            query = query.Where(p => p.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(p => p.Name.Contains(s) || (p.Description != null && p.Description.Contains(s)));
        }

        if (q.MinPrice.HasValue) query = query.Where(p => p.Price >= q.MinPrice.Value);
        if (q.MaxPrice.HasValue) query = query.Where(p => p.Price <= q.MaxPrice.Value);
        if (q.InStockOnly) query = query.Where(p => p.Stock > 0);

        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, 100);
        var total = await query.CountAsync();

        var projected = query.ToProductDto();
        var ordered = (q.Sort ?? "").Trim().ToLowerInvariant() switch
        {
            "name_desc" => projected.OrderByDescending(p => p.Name),
            "price_asc" => projected.OrderBy(p => p.Price).ThenBy(p => p.Name),
            "price_desc" => projected.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
            "newest" => projected.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
            "rating" => projected.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.ReviewCount),
            _ => projected.OrderBy(p => p.Name)
        };

        var items = await ordered.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<ProductDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    /// <summary>Number of reviews per star (always 5,4,3,2,1 - zero if nobody gave that rating).</summary>
    public static async Task<List<RatingBucketDto>> RatingBreakdownAsync(FurniqContext db, int productId)
    {
        var counts = await db.Reviews.AsNoTracking()
            .Where(r => r.ProductId == productId)
            .GroupBy(r => r.Rating)
            .Select(g => new { Stars = g.Key, Count = g.Count() })
            .ToListAsync();

        return Enumerable.Range(1, 5).Reverse()
            .Select(stars => new RatingBucketDto
            {
                Stars = stars,
                Count = counts.FirstOrDefault(c => c.Stars == stars)?.Count ?? 0
            })
            .ToList();
    }
}
