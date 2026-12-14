using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly FurniqContext _db;

    public OrderController(FurniqContext db) => _db = db;

    /// <summary>Allowed statuses / payment / shipping methods (fill the dropdowns with this).</summary>
    [HttpGet("options")]
    public ActionResult<OrderOptionsDto> GetOptions() => new OrderOptionsDto
    {
        Statuses = OrderRules.Statuses,
        PaymentMethods = OrderRules.PaymentMethods,
        ShippingMethods = OrderRules.ShippingMethods
    };

    /// <summary>
    /// Admin order list. Query string: userId, status, paymentMethod, shippingMethod, from, to, search,
    /// sort (date_desc | date_asc | total_desc | total_asc), page, pageSize.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetAll([FromQuery] OrderQueryParams q)
    {
        IQueryable<Order> query = _db.Orders.AsNoTracking();

        if (q.UserId.HasValue) query = query.Where(o => o.UserId == q.UserId.Value);

        if (!string.IsNullOrWhiteSpace(q.Status))
        {
            var status = q.Status.Trim();
            query = query.Where(o => o.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(q.PaymentMethod))
        {
            var payment = q.PaymentMethod.Trim();
            query = query.Where(o => o.PaymentMethod == payment);
        }

        if (!string.IsNullOrWhiteSpace(q.ShippingMethod))
        {
            var shipping = q.ShippingMethod.Trim();
            query = query.Where(o => o.ShippingMethod == shipping);
        }

        if (q.From.HasValue)
        {
            var from = q.From.Value.Date;
            query = query.Where(o => o.OrderDate >= from);
        }

        if (q.To.HasValue)
        {
            var toExclusive = q.To.Value.Date.AddDays(1);
            query = query.Where(o => o.OrderDate < toExclusive);
        }

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(o => o.User.Name.Contains(s) || o.Product.Name.Contains(s));
        }

        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, 100);
        var total = await query.CountAsync();

        var ordered = (q.Sort ?? "").Trim().ToLowerInvariant() switch
        {
            "date_asc" => query.OrderBy(o => o.OrderDate).ThenBy(o => o.Id),
            "total_desc" => query.OrderByDescending(o => o.TotalPrice).ThenByDescending(o => o.Id),
            "total_asc" => query.OrderBy(o => o.TotalPrice).ThenBy(o => o.Id),
            _ => query.OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.Id)
        };

        var items = await ordered.Skip((page - 1) * pageSize).Take(pageSize).ToOrderDto().ToListAsync();

        return new PagedResult<OrderDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await _db.Orders.AsNoTracking().Where(o => o.Id == id).ToOrderDto().FirstOrDefaultAsync();
        if (order == null) return NotFound(new { message = "Order not found." });
        return order;
    }

    /// <summary>Order history of one user, newest first. Optional ?status=Shipped</summary>
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<OrderDto>>> GetByUser(int userId, [FromQuery] string? status)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == userId)) return NotFound(new { message = "User not found." });

        IQueryable<Order> query = _db.Orders.AsNoTracking().Where(o => o.UserId == userId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var s = status.Trim();
            query = query.Where(o => o.Status == s);
        }

        return await query.OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.Id).ToOrderDto().ToListAsync();
    }

    /// <summary>
    /// Turns the whole cart of the user into orders (one order row per cart line), lowers the stock
    /// and empties the cart. Everything is saved in one transaction.
    /// </summary>
    [HttpPost("checkout")]
    public async Task<ActionResult<CheckoutResultDto>> Checkout(CheckoutDto dto)
    {
        var payment = OrderRules.Match(OrderRules.PaymentMethods, dto.PaymentMethod);
        var shipping = OrderRules.Match(OrderRules.ShippingMethods, dto.ShippingMethod);
        if (payment == null) return BadRequest(new { message = "Unknown payment method.", allowed = OrderRules.PaymentMethods });
        if (shipping == null) return BadRequest(new { message = "Unknown shipping method.", allowed = OrderRules.ShippingMethods });

        if (!await _db.Users.AnyAsync(u => u.Id == dto.UserId))
            return BadRequest(new { message = "User not found." });

        var cart = await _db.CartItems.Include(c => c.Product).Where(c => c.UserId == dto.UserId).ToListAsync();
        if (cart.Count == 0) return BadRequest(new { message = "The cart is empty." });

        var problems = new List<string>();
        foreach (var c in cart)
        {
            if (c.Product.Active != true)
                problems.Add($"'{c.Product.Name}' is no longer available.");
            else if (c.Product.Stock < c.Quantity)
                problems.Add($"Not enough stock for '{c.Product.Name}' (requested {c.Quantity}, available {c.Product.Stock}).");
        }

        if (problems.Count > 0)
            return Conflict(new { message = "Some items in the cart can not be ordered.", problems });

        var now = DateTime.Now;
        var orders = new List<Order>();

        foreach (var c in cart)
        {
            c.Product.Stock -= c.Quantity;

            var order = new Order
            {
                UserId = dto.UserId,
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                UnitPrice = c.Product.Price,
                TotalPrice = c.Product.Price * c.Quantity,
                OrderDate = now,
                Status = OrderRules.Processing,
                PaymentMethod = payment,
                ShippingMethod = shipping
            };

            _db.Orders.Add(order);
            orders.Add(order);
        }

        _db.CartItems.RemoveRange(cart);
        await _db.SaveChangesAsync(); // one SaveChanges = one transaction

        return await BuildResultAsync(orders);
    }

    /// <summary>Order one product directly, without the cart.</summary>
    [HttpPost("buy-now")]
    public async Task<ActionResult<CheckoutResultDto>> BuyNow(BuyNowDto dto)
    {
        var payment = OrderRules.Match(OrderRules.PaymentMethods, dto.PaymentMethod);
        var shipping = OrderRules.Match(OrderRules.ShippingMethods, dto.ShippingMethod);
        if (payment == null) return BadRequest(new { message = "Unknown payment method.", allowed = OrderRules.PaymentMethods });
        if (shipping == null) return BadRequest(new { message = "Unknown shipping method.", allowed = OrderRules.ShippingMethods });

        if (!await _db.Users.AnyAsync(u => u.Id == dto.UserId))
            return BadRequest(new { message = "User not found." });

        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId);
        if (product == null || product.Active != true)
            return BadRequest(new { message = "Product not found or not available." });

        if (product.Stock < dto.Quantity)
            return Conflict(new { message = $"Only {product.Stock} piece(s) of '{product.Name}' in stock." });

        product.Stock -= dto.Quantity;

        var order = new Order
        {
            UserId = dto.UserId,
            ProductId = product.Id,
            Quantity = dto.Quantity,
            UnitPrice = product.Price,
            TotalPrice = product.Price * dto.Quantity,
            OrderDate = DateTime.Now,
            Status = OrderRules.Processing,
            PaymentMethod = payment,
            ShippingMethod = shipping
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return await BuildResultAsync(new List<Order> { order });
    }

    /// <summary>Admin: Processing -> Shipped -> Delivered. (Use /cancel to cancel.)</summary>
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, UpdateOrderStatusDto dto)
    {
        var status = OrderRules.Match(OrderRules.Statuses, dto.Status);
        if (status == null) return BadRequest(new { message = "Unknown status.", allowed = OrderRules.Statuses });
        if (status == OrderRules.Cancelled) return BadRequest(new { message = "Use PUT api/Order/{id}/cancel to cancel an order (it also restores the stock)." });

        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound(new { message = "Order not found." });

        if (order.Status == OrderRules.Cancelled)
            return BadRequest(new { message = "A cancelled order can not be changed." });

        order.Status = status;
        await _db.SaveChangesAsync();

        return (await _db.Orders.AsNoTracking().Where(o => o.Id == id).ToOrderDto().FirstOrDefaultAsync())!;
    }

    /// <summary>Cancel an order that is still "Processing" and give the pieces back to the stock.</summary>
    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id)
    {
        var order = await _db.Orders.Include(o => o.Product).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound(new { message = "Order not found." });

        if (order.Status != OrderRules.Processing)
            return BadRequest(new { message = $"Only orders in '{OrderRules.Processing}' status can be cancelled (this one is '{order.Status}')." });

        order.Status = OrderRules.Cancelled;
        order.Product.Stock += order.Quantity;
        await _db.SaveChangesAsync();

        return (await _db.Orders.AsNoTracking().Where(o => o.Id == id).ToOrderDto().FirstOrDefaultAsync())!;
    }

    /// <summary>Admin clean-up: only cancelled orders can be deleted.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound(new { message = "Order not found." });

        if (order.Status != OrderRules.Cancelled)
            return Conflict(new { message = "Only cancelled orders can be deleted." });

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<CheckoutResultDto> BuildResultAsync(List<Order> created)
    {
        var ids = created.Select(o => o.Id).ToList();
        var dtos = await _db.Orders.AsNoTracking()
            .Where(o => ids.Contains(o.Id))
            .OrderBy(o => o.Id)
            .ToOrderDto().ToListAsync();

        return new CheckoutResultDto
        {
            Orders = dtos,
            OrderCount = dtos.Count,
            GrandTotal = dtos.Sum(o => o.TotalPrice)
        };
    }
}
