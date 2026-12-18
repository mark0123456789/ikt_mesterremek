namespace valami_01.Modells.DTOs;

// ---------- storefront ----------
public class RatingBucketDto
{
    public int Stars { get; set; }
    public int Count { get; set; }
}

public class RatingSummaryDto
{
    public int ProductId { get; set; }
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<RatingBucketDto> Breakdown { get; set; } = new();
}

public class BestSellerDto
{
    public ProductDto Product { get; set; } = new();
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}

public class ProductSuggestionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
}

public class PriceRangeDto
{
    public decimal Min { get; set; }
    public decimal Max { get; set; }
}

// ---------- user area ----------
public class UserSummaryDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public int CartItemCount { get; set; }
    public int ReviewCount { get; set; }
    public DateTime? LastOrderDate { get; set; }
    public AddressDto? DefaultAddress { get; set; }
}

public class PurchasedProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int TimesOrdered { get; set; }
    public int UnitsBought { get; set; }
    public DateTime? LastOrderedAt { get; set; }
    public bool HasReviewed { get; set; }
}

// ---------- admin / dashboard ----------
public class DashboardDto
{
    public int TotalUsers { get; set; }
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public decimal Revenue { get; set; }          // without cancelled orders
    public decimal AverageOrderValue { get; set; }
    public int ReviewCount { get; set; }
    public double? AverageRating { get; set; }
    public List<StatusStatDto> OrdersByStatus { get; set; } = new();
    public List<OrderDto> RecentOrders { get; set; } = new();
}

public class StatusStatDto
{
    public string Status { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}

public class MethodStatDto
{
    public string Method { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}

public class MonthlySalesDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int OrderCount { get; set; }
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}

public class RevenueSummaryDto
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int OrderCount { get; set; }
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal AverageOrderValue { get; set; }
}

public class CategorySalesDto
{
    public string Category { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
}

public class CategoryStatDto
{
    public string Category { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int TotalStock { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal InventoryValue { get; set; }
}

public class InventorySummaryDto
{
    public int ProductCount { get; set; }
    public int ActiveProducts { get; set; }
    public int TotalUnits { get; set; }
    public decimal InventoryValue { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
}

public class TopCustomerDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
}

public class MonthlyRevenueDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}

public class AbandonedCartDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public decimal Total { get; set; }
    public DateTime? OldestItemAt { get; set; }
    public DateTime? LastActivityAt { get; set; }
}

public class CityStatDto
{
    public string City { get; set; } = string.Empty;
    public int AddressCount { get; set; }
    public int UserCount { get; set; }
}
