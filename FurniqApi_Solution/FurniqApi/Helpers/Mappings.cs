using valami_01.Modells;
using valami_01.Modells.DTOs;
using valami_01.Data;

namespace valami_01.Helpers;

/// <summary>
/// Entity -> DTO projections. The IQueryable versions are translated to SQL, so only the needed
/// columns are read (and the password hash never leaves the database).
/// </summary>
public static class Mappings
{
    public static IQueryable<UserDto> ToUserDto(this IQueryable<AppUser> query) =>
        query.Select(u => new UserDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Phone = u.Phone,
            Role = u.Role ?? "user",
            RegistrationDate = u.RegistrationDate
        });

    public static IQueryable<AddressDto> ToAddressDto(this IQueryable<Address> query) =>
        query.Select(a => new AddressDto
        {
            Id = a.Id,
            UserId = a.UserId,
            Name = a.Name,
            PostalCode = a.PostalCode,
            City = a.City,
            Street = a.Street,
            HouseNumber = a.HouseNumber,
            IsDefault = a.IsDefault ?? false
        });

    public static IQueryable<CategoryDto> ToCategoryDto(this IQueryable<Category> query, FurniqContext db) =>
        query.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ImgUrl = c.ImgUrl,
            IsActive = c.IsActive ?? false,
            IsFeatured = c.IsFeatured ?? false,
            DisplayOrder = c.DisplayOrder ?? 0,
            ProductCount = db.Products.Count(p => p.Category == c.Name && p.Active == true)
        });

    public static IQueryable<ProductDto> ToProductDto(this IQueryable<Product> query) =>
        query.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Category = p.Category,
            ImageUrl = p.ImageUrl,
            Active = p.Active ?? false,
            CreatedAt = p.CreatedAt,
            AverageRating = p.Reviews.Average(r => (double?)r.Rating),
            ReviewCount = p.Reviews.Count()
        });

    public static IQueryable<CartItemDto> ToCartItemDto(this IQueryable<CartItem> query) =>
        query.Select(c => new CartItemDto
        {
            Id = c.Id,
            UserId = c.UserId,
            ProductId = c.ProductId,
            ProductName = c.Product.Name,
            ImageUrl = c.Product.ImageUrl,
            Category = c.Product.Category,
            UnitPrice = c.Product.Price,
            Quantity = c.Quantity,
            LineTotal = c.Product.Price * c.Quantity,
            Stock = c.Product.Stock,
            AddedAt = c.AddedAt
        });

    public static IQueryable<OrderDto> ToOrderDto(this IQueryable<Order> query) =>
        query.Select(o => new OrderDto
        {
            Id = o.Id,
            UserId = o.UserId,
            UserName = o.User.Name,
            UserEmail = o.User.Email,
            ProductId = o.ProductId,
            ProductName = o.Product.Name,
            ImageUrl = o.Product.ImageUrl,
            Quantity = o.Quantity,
            UnitPrice = o.UnitPrice,
            TotalPrice = o.TotalPrice,
            OrderDate = o.OrderDate,
            Status = o.Status,
            PaymentMethod = o.PaymentMethod,
            ShippingMethod = o.ShippingMethod
        });

    public static IQueryable<ReviewDto> ToReviewDto(this IQueryable<Review> query) =>
        query.Select(r => new ReviewDto
        {
            Id = r.Id,
            UserId = r.UserId,
            UserName = r.User.Name,
            ProductId = r.ProductId,
            ProductName = r.Product.Name,
            Rating = r.Rating,
            Comment = r.Comment,
            CreatedAt = r.CreatedAt
        });

    // ---- in-memory versions (for an entity we just created/changed) ----

    public static UserDto ToDto(this AppUser u) => new()
    {
        Id = u.Id,
        Name = u.Name,
        Email = u.Email,
        Phone = u.Phone,
        Role = u.Role ?? "user",
        RegistrationDate = u.RegistrationDate
    };

    public static AddressDto ToDto(this Address a) => new()
    {
        Id = a.Id,
        UserId = a.UserId,
        Name = a.Name,
        PostalCode = a.PostalCode,
        City = a.City,
        Street = a.Street,
        HouseNumber = a.HouseNumber,
        IsDefault = a.IsDefault ?? false
    };
}
