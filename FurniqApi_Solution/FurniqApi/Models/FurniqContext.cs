using Microsoft.EntityFrameworkCore;

namespace valami_01.Modells;

public class FurniqContext : DbContext
{
    public static readonly string[] RoomTables =
    {
        "bathroom", "bedroom", "dining_room", "hallway",
        "home_office", "kitchen", "living_room", "outdoor_garden"
    };

    public FurniqContext(DbContextOptions<FurniqContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Review> Reviews => Set<Review>();

    // read-only view over the 8 room tables
    public DbSet<RoomItem> RoomItems => Set<RoomItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var roomSql = string.Join(
            "\nUNION ALL\n",
            RoomTables.Select(t =>
                $"SELECT '{t}' AS Room, id AS Id, name AS Name, description AS Description, " +
                $"price AS Price, stock AS Stock, image_url AS ImageUrl, active AS Active FROM `{t}`"));

        modelBuilder.Entity<RoomItem>(e =>
        {
            e.HasNoKey();
            e.ToSqlQuery(roomSql);
        });
    }
}
