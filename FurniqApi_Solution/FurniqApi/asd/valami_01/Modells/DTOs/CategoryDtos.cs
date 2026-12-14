using System.ComponentModel.DataAnnotations;

namespace valami_01.Modells.DTOs;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImgUrl { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public int ProductCount { get; set; }
}

public class AddCategoryDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    [StringLength(1000)]
    public string? ImgUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
}

public class UpdateCategoryDto
{
    [StringLength(100)] public string? Name { get; set; }
    [StringLength(255)] public string? Description { get; set; }
    [StringLength(1000)] public string? ImgUrl { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsFeatured { get; set; }
    public int? DisplayOrder { get; set; }
}
