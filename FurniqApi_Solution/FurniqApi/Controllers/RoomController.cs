using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Modells;
using valami_01.Modells.DTOs;
namespace FurniqApi.Controllers;

/// <summary>A szobánkénti terméktáblák (bathroom, bedroom, hallway, kitchen, livingroom) egységes kezelése.</summary>
[ApiController]
[Route("api/rooms")]
public class RoomController(FurniqContext db) : ControllerBase
{
    private static readonly string[] RoomNames = FurniqContext.RoomTables;
    private readonly FurniqContext db = db;

    private IQueryable<RoomItemDto>? Query(string room)
    {
        var key = NormalizeRoom(room);
        if (key is null) return null;

        return db.RoomItems.AsNoTracking()
            .Where(r => r.Room == key)
            .Select(r => new RoomItemDto
            {
                Room = r.Room,
                RoomName = key,
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Price = r.Price,
                Stock = r.Stock,
                ImageUrl = r.ImageUrl,
                Active = r.Active ?? false
            });
    }

    private static string? NormalizeRoom(string? room)
    {
        if (string.IsNullOrWhiteSpace(room)) return null;
        var key = room.Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_');
        return RoomNames.Contains(key) ? key : null;
    }

    [HttpGet]
    public ActionResult<string[]> GetRooms() => RoomNames;

    /// <summary>Az összes szoba termékei egy listában (opcionális keresés / ársáv).</summary>
    [HttpGet("all")]
    public async Task<ActionResult<List<RoomItemDto>>> GetAllRooms([FromQuery] string? search, [FromQuery] decimal? maxPrice)
    {
        var result = new List<RoomItemDto>();
        foreach (var name in RoomNames)
        {
            var q = Query(name)!;
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Name.Contains(search));
            if (maxPrice.HasValue) q = q.Where(x => x.Price <= maxPrice);
            result.AddRange(await q.ToListAsync());
        }
        return result.OrderBy(x => x.Price).ToList();
    }

    /// <summary>Szobánkénti összesítés: darabszám, készlet, készletérték, átlagár.</summary>
    [HttpGet("summary")]
    public async Task<ActionResult<object>> Summary()
    {
        var list = new List<object>();
        foreach (var name in RoomNames)
        {
            var items = await Query(name)!.ToListAsync();
            list.Add(new
            {
                Room = name,
                ItemCount = items.Count,
                TotalStock = items.Sum(i => i.Stock),
                StockValue = items.Sum(i => i.Price * i.Stock),
                AvgPrice = items.Count == 0 ? 0 : items.Average(i => i.Price)
            });
        }
        return list;
    }

    [HttpGet("{room}")]
    public async Task<ActionResult<List<RoomItemDto>>> GetByRoom(string room, [FromQuery] string? search,
        [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] bool? inStock)
    {
        var q = Query(room);
        if (q is null) return NotFound(new { message = $"Ismeretlen szoba. Elérhető: {string.Join(", ", RoomNames)}." });
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Name.Contains(search) || (x.Description != null && x.Description.Contains(search)));
        if (minPrice.HasValue) q = q.Where(x => x.Price >= minPrice);
        if (maxPrice.HasValue) q = q.Where(x => x.Price <= maxPrice);
        if (inStock == true) q = q.Where(x => x.Stock > 0);
        return await q.OrderBy(x => x.Name).ToListAsync();
    }

    [HttpGet("{room}/{id:int}")]
    public async Task<ActionResult<RoomItemDto>> GetOne(string room, int id)
    {
        var q = Query(room);
        if (q is null) return NotFound(new { message = "Ismeretlen szoba." });
        var item = await q.FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : item;
    }

    [HttpPost("{room}")]
    public async Task<ActionResult<RoomItemDto>> Create(string room, AddRoomItemDto dto)
    {
        var key = NormalizeRoom(room);
        if (key is null) return NotFound(new { message = "Ismeretlen szoba." });

        var insertSql = "INSERT INTO `" + key + "` (name, description, price, stock, image_url, active) VALUES ({0}, {1}, {2}, {3}, {4}, {5})";
        await db.Database.ExecuteSqlRawAsync(insertSql, dto.Name, dto.Description, dto.Price, dto.Stock, dto.ImageUrl, dto.Active);

        var item = await db.RoomItems.AsNoTracking()
            .Where(r => r.Room == key && r.Name == dto.Name)
            .OrderByDescending(r => r.Id)
            .FirstAsync();

        return CreatedAtAction(nameof(GetOne), new { room = key, id = item.Id },
            new RoomItemDto
            {
                Room = item.Room,
                RoomName = key,
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                Stock = item.Stock,
                ImageUrl = item.ImageUrl,
                Active = item.Active ?? false
            });
    }

    [HttpPut("{room}/{id:int}")]
    public async Task<IActionResult> Update(string room, int id, UpdateRoomItemDto dto)
    {
        var key = NormalizeRoom(room);
        if (key is null) return NotFound(new { message = "Ismeretlen szoba." });
        if (!await db.RoomItems.AsNoTracking().AnyAsync(r => r.Room == key && r.Id == id)) return NotFound();

        var updateSql = "UPDATE `" + key + "` SET name = {0}, description = {1}, price = {2}, stock = {3}, image_url = {4}, active = {5} WHERE id = {6}";
        await db.Database.ExecuteSqlRawAsync(updateSql, dto.Name, dto.Description, dto.Price, dto.Stock, dto.ImageUrl, dto.Active, id);
        return NoContent();
    }

    [HttpPut("{room}/{id:int}/stock")]
    public async Task<ActionResult<object>> ChangeStock(string room, int id, StockChangeDto dto)
    {
        var key = NormalizeRoom(room);
        if (key is null) return NotFound(new { message = "Ismeretlen szoba." });

        var item = await db.RoomItems.AsNoTracking().FirstOrDefaultAsync(r => r.Room == key && r.Id == id);
        if (item is null) return NotFound();
        var newStock = item.Stock + dto.Delta;
        if (newStock < 0) return BadRequest(new { message = "A készlet nem mehet nulla alá." });

        var stockSql = "UPDATE `" + key + "` SET stock = {0} WHERE id = {1}";
        await db.Database.ExecuteSqlRawAsync(stockSql, newStock, id);
        return new { item.Id, item.Name, Stock = newStock };
    }

    [HttpDelete("{room}/{id:int}")]
    public async Task<IActionResult> Delete(string room, int id)
    {
        var key = NormalizeRoom(room);
        if (key is null) return NotFound(new { message = "Ismeretlen szoba." });
        if (!await db.RoomItems.AsNoTracking().AnyAsync(r => r.Room == key && r.Id == id)) return NotFound();

        var deleteSql = "DELETE FROM `" + key + "` WHERE id = {0}";
        await db.Database.ExecuteSqlRawAsync(deleteSql, id);
        return NoContent();
    }
}
