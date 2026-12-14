using System.ComponentModel.DataAnnotations;

namespace valami_01.Modells.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool InStock => Stock > 0;
    public string? Category { get; set; }
    public string? ImageUrl { get; set; }
    public bool Active { get; set; }
    public DateTime? CreatedAt { get; set; }
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

public class ProductDetailDto
{
    public ProductDto Product { get; set; } = new();
    public List<RatingBucketDto> RatingBreakdown { get; set; } = new();
    public List<ReviewDto> Reviews { get; set; } = new();
    public List<ProductDto> RelatedProducts { get; set; } = new();
}

public class AddProductDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, 100000000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [StringLength(50)]
    public string? Category { get; set; }

    [StringLength(255)]
    public string? ImageUrl { get; set; }

    public bool Active { get; set; } = true;
}

public class UpdateProductDto
{
    [StringLength(100)] public string? Name { get; set; }
    public string? Description { get; set; }
    [Range(0, 100000000)] public decimal? Price { get; set; }
    [Range(0, int.MaxValue)] public int? Stock { get; set; }
    [StringLength(50)] public string? Category { get; set; }
    [StringLength(255)] public string? ImageUrl { get; set; }
    public bool? Active { get; set; }
}

public class UpdateStockDto
{
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}

public class AdjustStockDto
{
    /// <summary>Positive = goods received, negative = goods removed.</summary>
    public int Delta { get; set; }
}

public class SetActiveDto
{
    public bool Active { get; set; }
}

/// <summary>Query string for GET api/Product (and api/Category/{id}/products).</summary>
public class ProductQueryParams
{
    public string? Category { get; set; }
    public string? Search { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool InStockOnly { get; set; }
    public bool IncludeInactive { get; set; }

    /// <summary>name | name_desc | price_asc | price_desc | newest | rating</summary>
    public string? Sort { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}
