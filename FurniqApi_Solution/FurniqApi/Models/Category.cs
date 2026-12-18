using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace valami_01.Modells;

[Table("categories")]
public class Category
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    [MaxLength(255)]
    public string? Description { get; set; }

    [Column("imgUrl")]
    [MaxLength(1000)]
    public string? ImgUrl { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("is_featured")]
    public bool? IsFeatured { get; set; }

    [Column("display_order")]
    public int? DisplayOrder { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }
}
