using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private static readonly string[] Roles = { "user", "admin" };
    private readonly FurniqContext _db;

    public UserController(FurniqContext db) => _db = db;

    /// <summary>All users. Optional filters: ?role=admin&amp;search=anna</summary>
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll([FromQuery] string? role, [FromQuery] string? search)
    {
        IQueryable<AppUser> query = _db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(role))
        {
            var r = role.Trim();
            query = query.Where(u => u.Role == r);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(u => u.Name.Contains(s) || u.Email.Contains(s));
        }

        return await query.OrderBy(u => u.Name).ToUserDto().ToListAsync();
    }

    /// <summary>One user with addresses and a few counters (profile page).</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDetailDto>> GetById(int id)
    {
        var user = await _db.Users.AsNoTracking().Where(u => u.Id == id).ToUserDto().FirstOrDefaultAsync();
        if (user == null) return NotFound(new { message = "User not found." });

        var addresses = await _db.Addresses.AsNoTracking()
            .Where(a => a.UserId == id)
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id)
            .ToAddressDto().ToListAsync();

        var orders = _db.Orders.AsNoTracking().Where(o => o.UserId == id && o.Status != OrderRules.Cancelled);

        return new UserDetailDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
            RegistrationDate = user.RegistrationDate,
            Addresses = addresses,
            OrderCount = await orders.CountAsync(),
            TotalSpent = await orders.SumAsync(o => (decimal?)o.TotalPrice) ?? 0m,
            ReviewCount = await _db.Reviews.CountAsync(r => r.UserId == id),
            CartItemCount = await _db.CartItems.Where(c => c.UserId == id).SumAsync(c => (int?)c.Quantity) ?? 0
        };
    }

    /// <summary>Public sign-up. The role is always "user".</summary>
    [HttpPost("register")]
    public Task<ActionResult<UserDto>> Register(AddUserDto dto)
    {
        dto.Role = "user";
        return CreateInternal(dto);
    }

    /// <summary>Admin creates a user (can choose the role).</summary>
    [HttpPost]
    public Task<ActionResult<UserDto>> Create(AddUserDto dto) => CreateInternal(dto);

    private async Task<ActionResult<UserDto>> CreateInternal(AddUserDto dto)
    {
        var email = dto.Email.Trim();
        var role = string.IsNullOrWhiteSpace(dto.Role) ? "user" : dto.Role.Trim().ToLowerInvariant();

        if (!Roles.Contains(role)) return BadRequest(new { message = "Role must be 'user' or 'admin'." });
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new { message = "This email address is already registered." });

        var user = new AppUser
        {
            Name = dto.Name.Trim(),
            Email = email,
            PasswordHash = PasswordHelper.Hash(dto.Password),
            Phone = dto.Phone?.Trim(),
            Role = role,
            RegistrationDate = DateTime.Now
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user.ToDto());
    }

    /// <summary>Checks email + password and returns the user (there is no token yet).</summary>
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto dto)
    {
        var email = dto.Email.Trim();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !PasswordHelper.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        // old seed users still have a plain text password -> upgrade to a hash now
        if (!PasswordHelper.IsHashed(user.PasswordHash))
        {
            user.PasswordHash = PasswordHelper.Hash(dto.Password);
            await _db.SaveChangesAsync();
        }

        return user.ToDto();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserDto>> Update(int id, UpdateUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { message = "User not found." });

        if (dto.Email != null)
        {
            var email = dto.Email.Trim();
            if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != id))
                return Conflict(new { message = "This email address is already registered." });
            user.Email = email;
        }

        if (dto.Role != null)
        {
            var role = dto.Role.Trim().ToLowerInvariant();
            if (!Roles.Contains(role)) return BadRequest(new { message = "Role must be 'user' or 'admin'." });
            user.Role = role;
        }

        if (dto.Name != null) user.Name = dto.Name.Trim();
        if (dto.Phone != null) user.Phone = dto.Phone.Trim();

        await _db.SaveChangesAsync();
        return user.ToDto();
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ChangePassword(int id, ChangePasswordDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { message = "User not found." });

        if (!PasswordHelper.Verify(dto.CurrentPassword, user.PasswordHash))
            return BadRequest(new { message = "The current password is wrong." });

        user.PasswordHash = PasswordHelper.Hash(dto.NewPassword);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Deletes a user (and their addresses, cart and reviews). Users with orders can not be deleted,
    /// otherwise the order history would disappear too.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { message = "User not found." });

        if (await _db.Orders.AnyAsync(o => o.UserId == id))
            return Conflict(new { message = "This user has orders and can not be deleted." });

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
