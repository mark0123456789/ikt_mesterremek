using System.ComponentModel.DataAnnotations;

namespace valami_01.Modells.DTOs;

public class CartItemDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? Category { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public int Stock { get; set; }
    public bool Available => Stock >= Quantity;
    public DateTime? AddedAt { get; set; }
}

public class CartSummaryDto
{
    public int UserId { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public int DistinctItems { get; set; }
    public int ItemCount { get; set; }          // sum of quantities (cart badge)
    public decimal Total { get; set; }
    public bool CanCheckout { get; set; }       // false if empty or something is out of stock
}

public class AddToCartDto
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, 1000)]
    public int Quantity { get; set; }
}
