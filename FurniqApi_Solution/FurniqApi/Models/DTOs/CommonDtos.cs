namespace valami_01.Modells.DTOs;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class RoomItemDto
{
    public string Room { get; set; } = string.Empty;       // table name, e.g. "living_room"
    public string RoomName { get; set; } = string.Empty;   // display name, e.g. "Living Room"
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool InStock => Stock > 0;
    public string? ImageUrl { get; set; }
    public bool Active { get; set; }
}

public class RoomSummaryDto
{
    public string Room { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

public class AddRoomItemDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public bool Active { get; set; } = true;
}

public class UpdateRoomItemDto : AddRoomItemDto;

public class StockChangeDto
{
    public int Delta { get; set; }
}
