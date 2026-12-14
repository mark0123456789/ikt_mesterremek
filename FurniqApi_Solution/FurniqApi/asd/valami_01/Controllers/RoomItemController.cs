using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

/// <summary>
/// Read-only access to the 8 per-room tables (bathroom, bedroom, dining_room, hallway, home_office,
/// kitchen, living_room, outdoor_garden). These tables are separate from "products".
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RoomItemController : ControllerBase
{
    private static readonly Dictionary<string, string> RoomNames = new()
    {
        ["bathroom"] = "Bathroom",
        ["bedroom"] = "Bedroom",
        ["dining_room"] = "Dining Room",
        ["hallway"] = "Hallway",
        ["home_office"] = "Home Office",
        ["kitchen"] = "Kitchen",
        ["living_room"] = "Living Room",
        ["outdoor_garden"] = "Outdoor & Garden"
    };

    private readonly FurniqContext _db;

    public RoomItemController(FurniqContext db) => _db = db;

    /// <summary>The rooms with the number of items in each.</summary>
    [HttpGet("rooms")]
    public async Task<ActionResult<List<RoomSummaryDto>>> GetRooms()
    {
        var counts = await _db.RoomItems.AsNoTracking()
            .Where(r => r.Active == true)
            .GroupBy(r => r.Room)
            .Select(g => new { Room = g.Key, Count = g.Count() })
            .ToListAsync();

        return RoomNames
            .Select(kv => new RoomSummaryDto
            {
                Room = kv.Key,
                Name = kv.Value,
                ItemCount = counts.FirstOrDefault(c => c.Room == kv.Key)?.Count ?? 0
            })
            .ToList();
    }

    /// <summary>Items of all rooms. ?search=sofa&amp;includeInactive=true</summary>
    [HttpGet]
    public async Task<ActionResult<List<RoomItemDto>>> GetAll([FromQuery] string? search, [FromQuery] bool includeInactive = false)
        => await QueryAsync(null, search, includeInactive);

    /// <summary>Items of one room. The room can be written as living_room or living-room.</summary>
    [HttpGet("{room}")]
    public async Task<ActionResult<List<RoomItemDto>>> GetByRoom(string room, [FromQuery] string? search, [FromQuery] bool includeInactive = false)
    {
        var key = NormalizeRoom(room);
        if (key == null) return NotFound(new { message = "Unknown room.", rooms = RoomNames.Keys });
        return await QueryAsync(key, search, includeInactive);
    }

    [HttpGet("{room}/{id:int}")]
    public async Task<ActionResult<RoomItemDto>> GetOne(string room, int id)
    {
        var key = NormalizeRoom(room);
        if (key == null) return NotFound(new { message = "Unknown room.", rooms = RoomNames.Keys });

        var items = await QueryAsync(key, null, true);
        var item = items.FirstOrDefault(i => i.Id == id);
        if (item == null) return NotFound(new { message = "Item not found." });
        return item;
    }

    private async Task<List<RoomItemDto>> QueryAsync(string? room, string? search, bool includeInactive)
    {
        IQueryable<RoomItem> query = _db.RoomItems.AsNoTracking();

        if (room != null) query = query.Where(r => r.Room == room);
        if (!includeInactive) query = query.Where(r => r.Active == true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(r => r.Name.Contains(s) || (r.Description != null && r.Description.Contains(s)));
        }

        var items = await query
            .OrderBy(r => r.Room).ThenBy(r => r.Name)
            .Select(r => new RoomItemDto
            {
                Room = r.Room,
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Price = r.Price,
                Stock = r.Stock,
                ImageUrl = r.ImageUrl,
                Active = r.Active ?? false
            })
            .ToListAsync();

        foreach (var item in items)
            item.RoomName = RoomNames.TryGetValue(item.Room, out var name) ? name : item.Room;

        return items;
    }

    private static string? NormalizeRoom(string? room)
    {
        if (string.IsNullOrWhiteSpace(room)) return null;
        var key = room.Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_');
        return RoomNames.ContainsKey(key) ? key : null;
    }
}
