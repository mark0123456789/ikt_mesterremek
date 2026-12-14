using System.ComponentModel.DataAnnotations;

namespace valami_01.Modells.DTOs;

public class AddressDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

public class AddAddressDto
{
    [Required]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string PostalCode { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Street { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string HouseNumber { get; set; } = string.Empty;

    public bool IsDefault { get; set; }
}

public class UpdateAddressDto
{
    [StringLength(100)] public string? Name { get; set; }
    [StringLength(10)] public string? PostalCode { get; set; }
    [StringLength(50)] public string? City { get; set; }
    [StringLength(100)] public string? Street { get; set; }
    [StringLength(20)] public string? HouseNumber { get; set; }

    /// <summary>Send true to make this the default address (the previous default is cleared).</summary>
    public bool? IsDefault { get; set; }
}
