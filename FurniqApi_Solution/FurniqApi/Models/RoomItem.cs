using System.ComponentModel.DataAnnotations.Schema;

namespace valami_01.Modells;

/// <summary>
/// Read-only row coming from one of the 8 per-room tables (bathroom, bedroom, dining_room, hallway,
/// home_office, kitchen, living_room, outdoor_garden). They all have the same columns, so they are
/// read through one UNION ALL query (see FurniqContext). "Room" is the table name.
/// </summary>
public class RoomItem
{
    public string Room { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public bool? Active { get; set; }
}
