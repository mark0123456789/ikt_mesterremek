using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

/// <summary>
/// Read-only queries for the frontend: storefront (home page, search, product page),
/// customer area and admin dashboard / reports.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class QueriesController : ControllerBase
{
    private readonly FurniqContext _db;

    public QueriesController(FurniqContext db) => _db = db;

    // =====================================================================
    //  STOREFRONT
    // =====================================================================

    /// <summary>Newest active products (home page "New arrivals"). ?count=8</summary>
    [HttpGet("products/new-arrivals")]
    public async Task<ActionResult<List<ProductDto>>> NewArrivals([FromQuery] int count = 8)
    {
        count = Math.Clamp(count, 1, 50);
        return await _db.Products.AsNoTracking()
            .Where(p => p.Active == true)
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Take(count)
            .ToProductDto().ToListAsync();
    }

    /// <summary>Most sold products (cancelled orders do not count). ?count=8</summary>
    [HttpGet("products/best-sellers")]
    public async Task<ActionResult<List<BestSellerDto>>> BestSellers([FromQuery] int count = 8)
    {
        count = Math.Clamp(count, 1, 50);

        var sales = await _db.Orders.AsNoTracking()
            .Where(o => o.Status != OrderRules.Cancelled && o.Product.Active == true)
            .GroupBy(o => o.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                UnitsSold = g.Sum(o => o.Quantity),
                Revenue = g.Sum(o => o.TotalPrice)
            })
            .OrderByDescending(x => x.UnitsSold).ThenByDescending(x => x.Revenue)
            .Take(count)
            .ToListAsync();

        var ids = sales.Select(s => s.ProductId).ToList();
        var products = await _db.Products.AsNoTracking().Where(p => ids.Contains(p.Id)).ToProductDto().ToListAsync();

        return sales
            .Where(s => products.Any(p => p.Id == s.ProductId))
            .Select(s => new BestSellerDto
            {
                Product = products.First(p => p.Id == s.ProductId),
                UnitsSold = s.UnitsSold,
                Revenue = s.Revenue
            })
            .ToList();
    }

    /// <summary>Best rated products. ?count=8&amp;minReviews=1</summary>
    [HttpGet("products/top-rated")]
    public async Task<ActionResult<List<ProductDto>>> TopRated([FromQuery] int count = 8, [FromQuery] int minReviews = 1)
    {
        count = Math.Clamp(count, 1, 50);
        minReviews = Math.Max(1, minReviews);

        return await _db.Products.AsNoTracking()
            .Where(p => p.Active == true && p.Reviews.Count() >= minReviews)
            .ToProductDto()
            .OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.ReviewCount)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>Products with the most reviews. ?count=8</summary>
    [HttpGet("products/most-reviewed")]
    public async Task<ActionResult<List<ProductDto>>> MostReviewed([FromQuery] int count = 8)
    {
        count = Math.Clamp(count, 1, 50);

        return await _db.Products.AsNoTracking()
            .Where(p => p.Active == true && p.Reviews.Any())
            .ToProductDto()
            .OrderByDescending(p => p.ReviewCount).ThenByDescending(p => p.AverageRating)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>Search box autocomplete. ?q=sof&amp;count=8 (needs at least 2 characters)</summary>
    [HttpGet("products/suggestions")]
    public async Task<ActionResult<List<ProductSuggestionDto>>> Suggestions([FromQuery] string? q, [FromQuery] int count = 8)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2) return new List<ProductSuggestionDto>();

        var s = q.Trim();
        count = Math.Clamp(count, 1, 20);

        return await _db.Products.AsNoTracking()
            .Where(p => p.Active == true && (p.Name.Contains(s) || (p.Category != null && p.Category.Contains(s))))
            .OrderBy(p => p.Name)
            .Take(count)
            .Select(p => new ProductSuggestionDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                ImageUrl = p.ImageUrl
            })
            .ToListAsync();
    }

    /// <summary>Lowest and highest price (price slider). Optional ?category=Bedroom</summary>
    [HttpGet("products/price-range")]
    public async Task<ActionResult<PriceRangeDto>> PriceRange([FromQuery] string? category)
    {
        IQueryable<Product> query = _db.Products.AsNoTracking().Where(p => p.Active == true);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var c = category.Trim();
            query = query.Where(p => p.Category == c);
        }

        if (!await query.AnyAsync()) return new PriceRangeDto();

        return new PriceRangeDto
        {
            Min = await query.MinAsync(p => p.Price),
            Max = await query.MaxAsync(p => p.Price)
        };
    }

    /// <summary>Several products at once: ?ids=1&amp;ids=2&amp;ids=3 (wishlist, recently viewed). Max 50.</summary>
    [HttpGet("products/by-ids")]
    public async Task<ActionResult<List<ProductDto>>> ByIds([FromQuery] int[] ids)
    {
        var wanted = ids.Distinct().Take(50).ToList();
        if (wanted.Count == 0) return new List<ProductDto>();

        var products = await _db.Products.AsNoTracking().Where(p => wanted.Contains(p.Id)).ToProductDto().ToListAsync();

        // keep the order of the request
        return products.OrderBy(p => wanted.IndexOf(p.Id)).ToList();
    }

    /// <summary>Other products of the same category. ?count=4</summary>
    [HttpGet("products/{id:int}/related")]
    public async Task<ActionResult<List<ProductDto>>> Related(int id, [FromQuery] int count = 4)
    {
        count = Math.Clamp(count, 1, 20);

        var category = await _db.Products.AsNoTracking().Where(p => p.Id == id).Select(p => p.Category).FirstOrDefaultAsync();
        if (!await _db.Products.AnyAsync(p => p.Id == id)) return NotFound(new { message = "Product not found." });
        if (category == null) return new List<ProductDto>();

        return await _db.Products.AsNoTracking()
            .Where(p => p.Id != id && p.Active == true && p.Category == category)
            .OrderByDescending(p => p.Reviews.Count()).ThenBy(p => p.Name)
            .Take(count)
            .ToProductDto().ToListAsync();
    }

    /// <summary>Average rating + number of 5/4/3/2/1 star reviews of a product.</summary>
    [HttpGet("products/{id:int}/rating-summary")]
    public async Task<ActionResult<RatingSummaryDto>> RatingSummary(int id)
    {
        if (!await _db.Products.AnyAsync(p => p.Id == id)) return NotFound(new { message = "Product not found." });

        var reviews = _db.Reviews.AsNoTracking().Where(r => r.ProductId == id);

        return new RatingSummaryDto
        {
            ProductId = id,
            AverageRating = await reviews.AverageAsync(r => (double?)r.Rating),
            ReviewCount = await reviews.CountAsync(),
            Breakdown = await ProductQueries.RatingBreakdownAsync(_db, id)
        };
    }

    // =====================================================================
    //  CUSTOMER AREA
    // =====================================================================

    /// <summary>Account overview: order count, total spent, cart size, last order, default address.</summary>
    [HttpGet("users/{userId:int}/summary")]
    public async Task<ActionResult<UserSummaryDto>> UserSummary(int userId)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return NotFound(new { message = "User not found." });

        var validOrders = _db.Orders.AsNoTracking().Where(o => o.UserId == userId && o.Status != OrderRules.Cancelled);

        var defaultAddress = await _db.Addresses.AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id)
            .ToAddressDto().FirstOrDefaultAsync();

        return new UserSummaryDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            OrderCount = await validOrders.CountAsync(),
            TotalSpent = await validOrders.SumAsync(o => (decimal?)o.TotalPrice) ?? 0m,
            CartItemCount = await _db.CartItems.Where(c => c.UserId == userId).SumAsync(c => (int?)c.Quantity) ?? 0,
            ReviewCount = await _db.Reviews.CountAsync(r => r.UserId == userId),
            LastOrderDate = await _db.Orders.Where(o => o.UserId == userId).MaxAsync(o => o.OrderDate),
            DefaultAddress = defaultAddress
        };
    }

    /// <summary>
    /// Products the user has bought (cancelled orders excluded) with a "hasReviewed" flag.
    /// ?notReviewedOnly=true gives the products the user can still review.
    /// </summary>
    [HttpGet("users/{userId:int}/purchased-products")]
    public async Task<ActionResult<List<PurchasedProductDto>>> PurchasedProducts(int userId, [FromQuery] bool notReviewedOnly = false)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == userId)) return NotFound(new { message = "User not found." });

        var rows = await _db.Orders.AsNoTracking()
            .Where(o => o.UserId == userId && o.Status != OrderRules.Cancelled)
            .GroupBy(o => new { o.ProductId, o.Product.Name, o.Product.ImageUrl })
            .Select(g => new PurchasedProductDto
            {
                ProductId = g.Key.ProductId,
                Name = g.Key.Name,
                ImageUrl = g.Key.ImageUrl,
                TimesOrdered = g.Count(),
                UnitsBought = g.Sum(o => o.Quantity),
                LastOrderedAt = g.Max(o => o.OrderDate)
            })
            .OrderByDescending(x => x.LastOrderedAt)
            .ToListAsync();

        var reviewed = await _db.Reviews.AsNoTracking().Where(r => r.UserId == userId).Select(r => r.ProductId).ToListAsync();
        foreach (var row in rows) row.HasReviewed = reviewed.Contains(row.ProductId);

        return notReviewedOnly ? rows.Where(r => !r.HasReviewed).ToList() : rows;
    }

    /// <summary>The user's cart items that can not be ordered right now (out of stock / inactive).</summary>
    [HttpGet("users/{userId:int}/cart-problems")]
    public async Task<ActionResult<List<CartItemDto>>> CartProblems(int userId)
    {
        return await _db.CartItems.AsNoTracking()
            .Where(c => c.UserId == userId && (c.Product.Active != true || c.Product.Stock < c.Quantity))
            .ToCartItemDto().ToListAsync();
    }

    // =====================================================================
    //  ADMIN: DASHBOARD & REPORTS
    // =====================================================================

    /// <summary>Everything for the admin start page in one call. ?lowStockThreshold=5</summary>
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard([FromQuery] int lowStockThreshold = 5)
    {
        var validOrders = _db.Orders.AsNoTracking().Where(o => o.Status != OrderRules.Cancelled);
        var validOrderCount = await validOrders.CountAsync();
        var revenue = await validOrders.SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;

        return new DashboardDto
        {
            TotalUsers = await _db.Users.CountAsync(u => u.Role == "user"),
            TotalProducts = await _db.Products.CountAsync(),
            ActiveProducts = await _db.Products.CountAsync(p => p.Active == true),
            LowStockProducts = await _db.Products.CountAsync(p => p.Active == true && p.Stock > 0 && p.Stock <= lowStockThreshold),
            OutOfStockProducts = await _db.Products.CountAsync(p => p.Active == true && p.Stock == 0),
            TotalOrders = await _db.Orders.CountAsync(),
            PendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderRules.Processing),
            Revenue = revenue,
            AverageOrderValue = validOrderCount == 0 ? 0m : Math.Round(revenue / validOrderCount, 2),
            ReviewCount = await _db.Reviews.CountAsync(),
            AverageRating = await _db.Reviews.AverageAsync(r => (double?)r.Rating),
            OrdersByStatus = await GetStatusStatsAsync(),
            RecentOrders = await _db.Orders.AsNoTracking()
                .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.Id)
                .Take(5).ToOrderDto().ToListAsync()
        };
    }

    /// <summary>Number of orders and revenue per status.</summary>
    [HttpGet("orders/by-status")]
    public async Task<ActionResult<List<StatusStatDto>>> OrdersByStatus() => await GetStatusStatsAsync();

    /// <summary>Latest orders. ?count=10</summary>
    [HttpGet("orders/recent")]
    public async Task<ActionResult<List<OrderDto>>> RecentOrders([FromQuery] int count = 10)
    {
        count = Math.Clamp(count, 1, 100);
        return await _db.Orders.AsNoTracking()
            .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.Id)
            .Take(count)
            .ToOrderDto().ToListAsync();
    }

    /// <summary>Orders that still have to be handled (Processing, oldest first) - the "to do" list for the warehouse.</summary>
    [HttpGet("orders/pending")]
    public async Task<ActionResult<List<OrderDto>>> PendingOrders()
    {
        return await _db.Orders.AsNoTracking()
            .Where(o => o.Status == OrderRules.Processing)
            .OrderBy(o => o.OrderDate).ThenBy(o => o.Id)
            .ToOrderDto().ToListAsync();
    }

    /// <summary>Sales per month of a year (always 12 rows, cancelled orders excluded). ?year=2026</summary>
    [HttpGet("orders/monthly-sales")]
    public async Task<ActionResult<List<MonthlySalesDto>>> MonthlySales([FromQuery] int? year)
    {
        var y = year ?? DateTime.Now.Year;

        var rows = await _db.Orders.AsNoTracking()
            .Where(o => o.OrderDate != null && o.OrderDate.Value.Year == y && o.Status != OrderRules.Cancelled)
            .GroupBy(o => o.OrderDate!.Value.Month)
            .Select(g => new
            {
                Month = g.Key,
                OrderCount = g.Count(),
                UnitsSold = g.Sum(o => o.Quantity),
                Revenue = g.Sum(o => o.TotalPrice)
            })
            .ToListAsync();

        return Enumerable.Range(1, 12)
            .Select(m =>
            {
                var r = rows.FirstOrDefault(x => x.Month == m);
                return new MonthlySalesDto
                {
                    Year = y,
                    Month = m,
                    OrderCount = r?.OrderCount ?? 0,
                    UnitsSold = r?.UnitsSold ?? 0,
                    Revenue = r?.Revenue ?? 0m
                };
            })
            .ToList();
    }

    /// <summary>Revenue, units and average order value in a date range. ?from=2026-11-01&amp;to=2026-11-30</summary>
    [HttpGet("orders/revenue")]
    public async Task<ActionResult<RevenueSummaryDto>> Revenue([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        IQueryable<Order> query = _db.Orders.AsNoTracking().Where(o => o.Status != OrderRules.Cancelled);

        if (from.HasValue)
        {
            var f = from.Value.Date;
            query = query.Where(o => o.OrderDate >= f);
        }

        if (to.HasValue)
        {
            var t = to.Value.Date.AddDays(1);
            query = query.Where(o => o.OrderDate < t);
        }

        var count = await query.CountAsync();
        var revenue = await query.SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;

        return new RevenueSummaryDto
        {
            From = from,
            To = to,
            OrderCount = count,
            UnitsSold = await query.SumAsync(o => (int?)o.Quantity) ?? 0,
            Revenue = revenue,
            AverageOrderValue = count == 0 ? 0m : Math.Round(revenue / count, 2)
        };
    }

    /// <summary>Sales per product category (cancelled orders excluded), best first.</summary>
    [HttpGet("orders/revenue-by-category")]
    public async Task<ActionResult<List<CategorySalesDto>>> RevenueByCategory()
    {
        var rows = await _db.Orders.AsNoTracking()
            .Where(o => o.Status != OrderRules.Cancelled)
            .GroupBy(o => o.Product.Category)
            .Select(g => new
            {
                Category = g.Key,
                OrderCount = g.Count(),
                UnitsSold = g.Sum(o => o.Quantity),
                Revenue = g.Sum(o => o.TotalPrice)
            })
            .OrderByDescending(x => x.Revenue)
            .ToListAsync();

        return rows.Select(r => new CategorySalesDto
        {
            Category = r.Category ?? "(none)",
            OrderCount = r.OrderCount,
            UnitsSold = r.UnitsSold,
            Revenue = r.Revenue
        }).ToList();
    }

    /// <summary>How often each payment method is used.</summary>
    [HttpGet("orders/payment-methods")]
    public async Task<ActionResult<List<MethodStatDto>>> PaymentMethods()
    {
        var rows = await _db.Orders.AsNoTracking()
            .GroupBy(o => o.PaymentMethod)
            .Select(g => new { Method = g.Key, OrderCount = g.Count(), Revenue = g.Sum(o => o.TotalPrice) })
            .OrderByDescending(x => x.OrderCount)
            .ToListAsync();

        return rows.Select(r => new MethodStatDto { Method = r.Method ?? "(none)", OrderCount = r.OrderCount, Revenue = r.Revenue }).ToList();
    }

    /// <summary>How often each shipping method is used.</summary>
    [HttpGet("orders/shipping-methods")]
    public async Task<ActionResult<List<MethodStatDto>>> ShippingMethods()
    {
        var rows = await _db.Orders.AsNoTracking()
            .GroupBy(o => o.ShippingMethod)
            .Select(g => new { Method = g.Key, OrderCount = g.Count(), Revenue = g.Sum(o => o.TotalPrice) })
            .OrderByDescending(x => x.OrderCount)
            .ToListAsync();

        return rows.Select(r => new MethodStatDto { Method = r.Method ?? "(none)", OrderCount = r.OrderCount, Revenue = r.Revenue }).ToList();
    }

    /// <summary>Customers who spent the most. ?count=5</summary>
    [HttpGet("users/top-customers")]
    public async Task<ActionResult<List<TopCustomerDto>>> TopCustomers([FromQuery] int count = 5)
    {
        count = Math.Clamp(count, 1, 50);

        return await _db.Orders.AsNoTracking()
            .Where(o => o.Status != OrderRules.Cancelled)
            .GroupBy(o => new { o.UserId, o.User.Name, o.User.Email })
            .Select(g => new TopCustomerDto
            {
                UserId = g.Key.UserId,
                Name = g.Key.Name,
                Email = g.Key.Email,
                OrderCount = g.Count(),
                TotalSpent = g.Sum(o => o.TotalPrice)
            })
            .OrderByDescending(x => x.TotalSpent)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>Users who have items in the cart that are older than N days. ?olderThanDays=7</summary>
    [HttpGet("carts/abandoned")]
    public async Task<ActionResult<List<AbandonedCartDto>>> AbandonedCarts([FromQuery] int olderThanDays = 7)
    {
        var cutoff = DateTime.Now.AddDays(-Math.Max(0, olderThanDays));

        var rows = await _db.CartItems.AsNoTracking()
            .GroupBy(c => new { c.UserId, c.User.Name, c.User.Email })
            .Select(g => new
            {
                g.Key.UserId,
                g.Key.Name,
                g.Key.Email,
                ItemCount = g.Sum(c => c.Quantity),
                Total = g.Sum(c => c.Quantity * c.Product.Price),
                Oldest = g.Min(c => c.AddedAt),
                Last = g.Max(c => c.AddedAt)
            })
            .ToListAsync();

        return rows
            .Where(r => r.Last != null && r.Last < cutoff)
            .OrderBy(r => r.Last)
            .Select(r => new AbandonedCartDto
            {
                UserId = r.UserId,
                UserName = r.Name,
                Email = r.Email,
                ItemCount = r.ItemCount,
                Total = r.Total,
                OldestItemAt = r.Oldest,
                LastActivityAt = r.Last
            })
            .ToList();
    }

    // ---------- inventory ----------

    /// <summary>Stock overview: units, value, low stock and out of stock counts. ?lowStockThreshold=5</summary>
    [HttpGet("inventory/summary")]
    public async Task<ActionResult<InventorySummaryDto>> InventorySummary([FromQuery] int lowStockThreshold = 5)
    {
        var active = _db.Products.AsNoTracking().Where(p => p.Active == true);

        return new InventorySummaryDto
        {
            ProductCount = await _db.Products.CountAsync(),
            ActiveProducts = await active.CountAsync(),
            TotalUnits = await active.SumAsync(p => (int?)p.Stock) ?? 0,
            InventoryValue = await active.SumAsync(p => (decimal?)(p.Price * p.Stock)) ?? 0m,
            LowStockCount = await active.CountAsync(p => p.Stock > 0 && p.Stock <= lowStockThreshold),
            OutOfStockCount = await active.CountAsync(p => p.Stock == 0)
        };
    }

    /// <summary>Active products that are running out (stock &lt;= threshold, includes 0), lowest stock first.</summary>
    [HttpGet("inventory/low-stock")]
    public async Task<ActionResult<List<ProductDto>>> LowStock([FromQuery] int threshold = 5)
    {
        return await _db.Products.AsNoTracking()
            .Where(p => p.Active == true && p.Stock <= threshold)
            .OrderBy(p => p.Stock).ThenBy(p => p.Name)
            .ToProductDto().ToListAsync();
    }

    /// <summary>Active products with zero stock.</summary>
    [HttpGet("inventory/out-of-stock")]
    public async Task<ActionResult<List<ProductDto>>> OutOfStock()
    {
        return await _db.Products.AsNoTracking()
            .Where(p => p.Active == true && p.Stock == 0)
            .OrderBy(p => p.Name)
            .ToProductDto().ToListAsync();
    }

    /// <summary>Products that nobody has ever ordered.</summary>
    [HttpGet("inventory/never-ordered")]
    public async Task<ActionResult<List<ProductDto>>> NeverOrdered()
    {
        return await _db.Products.AsNoTracking()
            .Where(p => !p.Orders.Any())
            .OrderBy(p => p.Name)
            .ToProductDto().ToListAsync();
    }

    /// <summary>Per category: number of products, units in stock, average price, stock value.</summary>
    [HttpGet("inventory/by-category")]
    public async Task<ActionResult<List<CategoryStatDto>>> InventoryByCategory()
    {
        var rows = await _db.Products.AsNoTracking()
            .Where(p => p.Active == true)
            .GroupBy(p => p.Category)
            .Select(g => new
            {
                Category = g.Key,
                ProductCount = g.Count(),
                TotalStock = g.Sum(p => p.Stock),
                AveragePrice = g.Average(p => p.Price),
                InventoryValue = g.Sum(p => p.Price * p.Stock)
            })
            .OrderBy(x => x.Category)
            .ToListAsync();

        return rows.Select(r => new CategoryStatDto
        {
            Category = r.Category ?? "(none)",
            ProductCount = r.ProductCount,
            TotalStock = r.TotalStock,
            AveragePrice = Math.Round(r.AveragePrice, 2),
            InventoryValue = r.InventoryValue
        }).ToList();
    }

    // ---------- customers ----------

    /// <summary>In which cities the customers live (from the saved addresses).</summary>
    [HttpGet("addresses/cities")]
    public async Task<ActionResult<List<CityStatDto>>> Cities()
    {
        return await _db.Addresses.AsNoTracking()
            .GroupBy(a => a.City)
            .Select(g => new CityStatDto
            {
                City = g.Key,
                AddressCount = g.Count(),
                UserCount = g.Select(a => a.UserId).Distinct().Count()
            })
            .OrderByDescending(x => x.UserCount).ThenBy(x => x.City)
            .ToListAsync();
    }

    // ---------------------------------------------------------------------

    private async Task<List<StatusStatDto>> GetStatusStatsAsync()
    {
        var rows = await _db.Orders.AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, OrderCount = g.Count(), Revenue = g.Sum(o => o.TotalPrice) })
            .ToListAsync();

        return rows
            .Select(r => new StatusStatDto { Status = r.Status ?? "Unknown", OrderCount = r.OrderCount, Revenue = r.Revenue })
            .OrderByDescending(r => r.OrderCount)
            .ToList();
    }
}
