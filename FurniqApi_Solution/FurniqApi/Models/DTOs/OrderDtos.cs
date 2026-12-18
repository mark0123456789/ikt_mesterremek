using System.ComponentModel.DataAnnotations;

namespace valami_01.Modells.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime? OrderDate { get; set; }
    public string? Status { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ShippingMethod { get; set; }
}

public class CheckoutDto
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required]
    public string ShippingMethod { get; set; } = string.Empty;
}

public class BuyNowDto : CheckoutDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; } = 1;
}

public class CheckoutResultDto
{
    public List<OrderDto> Orders { get; set; } = new();
    public int OrderCount { get; set; }
    public decimal GrandTotal { get; set; }
}

public class UpdateOrderStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}

public class OrderQueryParams
{
    public int? UserId { get; set; }
    public string? Status { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ShippingMethod { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    /// <summary>Matches customer name or product name.</summary>
    public string? Search { get; set; }

    /// <summary>date_desc (default) | date_asc | total_desc | total_asc</summary>
    public string? Sort { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class OrderOptionsDto
{
    public string[] Statuses { get; set; } = Array.Empty<string>();
    public string[] PaymentMethods { get; set; } = Array.Empty<string>();
    public string[] ShippingMethods { get; set; } = Array.Empty<string>();
}
