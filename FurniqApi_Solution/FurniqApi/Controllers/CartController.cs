using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly FurniqContext _db;

    public CartController(FurniqContext db) => _db = db;

    /// <summary>The whole cart of a user with totals (cart page).</summary>
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<CartSummaryDto>> GetCart(int userId)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == userId)) return NotFound(new { message = "User not found." });
        return await BuildSummaryAsync(userId);
    }

    /// <summary>Number of pieces in the cart (header badge).</summary>
    [HttpGet("user/{userId:int}/count")]
    public async Task<IActionResult> GetCount(int userId)
    {
        var count = await _db.CartItems.Where(c => c.UserId == userId).SumAsync(c => (int?)c.Quantity) ?? 0;
        return Ok(new { userId, count });
    }

    /// <summary>Add a product. If it is already in the cart the quantity is increased.</summary>
    [HttpPost]
    public async Task<ActionResult<CartSummaryDto>> Add(AddToCartDto dto)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == dto.UserId))
            return BadRequest(new { message = "User not found." });

        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == dto.ProductId);
        if (product == null || product.Active != true)
            return BadRequest(new { message = "Product not found or not available." });

        var item = await _db.CartItems.FirstOrDefaultAsync(c => c.UserId == dto.UserId && c.ProductId == dto.ProductId);
        var newQuantity = (item?.Quantity ?? 0) + dto.Quantity;

        if (newQuantity > product.Stock)
            return BadRequest(new { message = $"Only {product.Stock} piece(s) of '{product.Name}' in stock." });

        if (item == null)
        {
            _db.CartItems.Add(new CartItem
            {
                UserId = dto.UserId,
                ProductId = dto.ProductId,
                Quantity = newQuantity,
                AddedAt = DateTime.Now
            });
        }
        else
        {
            item.Quantity = newQuantity;
            item.AddedAt = DateTime.Now;
        }

        await _db.SaveChangesAsync();
        return await BuildSummaryAsync(dto.UserId);
    }

    /// <summary>Set the quantity of one cart line.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CartSummaryDto>> UpdateQuantity(int id, UpdateCartItemDto dto)
    {
        var item = await _db.CartItems.Include(c => c.Product).FirstOrDefaultAsync(c => c.Id == id);
        if (item == null) return NotFound(new { message = "Cart item not found." });

        if (dto.Quantity > item.Product.Stock)
            return BadRequest(new { message = $"Only {item.Product.Stock} piece(s) of '{item.Product.Name}' in stock." });

        item.Quantity = dto.Quantity;
        await _db.SaveChangesAsync();
        return await BuildSummaryAsync(item.UserId);
    }

    /// <summary>Remove one line from the cart. Returns the updated cart.</summary>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CartSummaryDto>> Remove(int id)
    {
        var item = await _db.CartItems.FindAsync(id);
        if (item == null) return NotFound(new { message = "Cart item not found." });

        var userId = item.UserId;
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return await BuildSummaryAsync(userId);
    }

    /// <summary>Empty the whole cart.</summary>
    [HttpDelete("user/{userId:int}")]
    public async Task<IActionResult> Clear(int userId)
    {
        var items = await _db.CartItems.Where(c => c.UserId == userId).ToListAsync();
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<CartSummaryDto> BuildSummaryAsync(int userId)
    {
        var items = await _db.CartItems.AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.AddedAt).ThenByDescending(c => c.Id)
            .ToCartItemDto().ToListAsync();

        return new CartSummaryDto
        {
            UserId = userId,
            Items = items,
            DistinctItems = items.Count,
            ItemCount = items.Sum(i => i.Quantity),
            Total = items.Sum(i => i.LineTotal),
            CanCheckout = items.Count > 0 && items.All(i => i.Available)
        };
    }
}
