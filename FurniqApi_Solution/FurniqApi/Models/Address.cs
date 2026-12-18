using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace valami_01.Modells;

[Table("addresses")]
public class Address
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("name")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Column("postal_code")]
    [MaxLength(10)]
    public string PostalCode { get; set; } = string.Empty;

    [Column("city")]
    [MaxLength(50)]
    public string City { get; set; } = string.Empty;

    [Column("street")]
    [MaxLength(100)]
    public string Street { get; set; } = string.Empty;

    [Column("house_number")]
    [MaxLength(20)]
    public string HouseNumber { get; set; } = string.Empty;

    [Column("is_default")]
    public bool? IsDefault { get; set; }

    [ForeignKey(nameof(UserId))]
    public AppUser User { get; set; } = null!;
}
