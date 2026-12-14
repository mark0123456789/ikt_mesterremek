using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using valami_01.Helpers;
using valami_01.Modells;
using valami_01.Modells.DTOs;

namespace valami_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AddressController : ControllerBase
{
    private readonly FurniqContext _db;

    public AddressController(FurniqContext db) => _db = db;

    /// <summary>Addresses of one user, default address first.</summary>
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<AddressDto>>> GetByUser(int userId)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == userId)) return NotFound(new { message = "User not found." });

        return await _db.Addresses.AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id)
            .ToAddressDto().ToListAsync();
    }

    [HttpGet("user/{userId:int}/default")]
    public async Task<ActionResult<AddressDto>> GetDefault(int userId)
    {
        var address = await _db.Addresses.AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id)
            .ToAddressDto().FirstOrDefaultAsync();

        if (address == null) return NotFound(new { message = "This user has no address." });
        return address;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AddressDto>> GetById(int id)
    {
        var address = await _db.Addresses.AsNoTracking().Where(a => a.Id == id).ToAddressDto().FirstOrDefaultAsync();
        if (address == null) return NotFound(new { message = "Address not found." });
        return address;
    }

    [HttpPost]
    public async Task<ActionResult<AddressDto>> Create(AddAddressDto dto)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == dto.UserId))
            return BadRequest(new { message = "User not found." });

        var hasAny = await _db.Addresses.AnyAsync(a => a.UserId == dto.UserId);

        var address = new Address
        {
            UserId = dto.UserId,
            Name = dto.Name.Trim(),
            PostalCode = dto.PostalCode.Trim(),
            City = dto.City.Trim(),
            Street = dto.Street.Trim(),
            HouseNumber = dto.HouseNumber.Trim(),
            IsDefault = dto.IsDefault || !hasAny // the first address is always the default
        };

        if (address.IsDefault == true) await ClearDefaultAsync(dto.UserId, null);

        _db.Addresses.Add(address);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = address.Id }, address.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AddressDto>> Update(int id, UpdateAddressDto dto)
    {
        var address = await _db.Addresses.FindAsync(id);
        if (address == null) return NotFound(new { message = "Address not found." });

        if (dto.Name != null) address.Name = dto.Name.Trim();
        if (dto.PostalCode != null) address.PostalCode = dto.PostalCode.Trim();
        if (dto.City != null) address.City = dto.City.Trim();
        if (dto.Street != null) address.Street = dto.Street.Trim();
        if (dto.HouseNumber != null) address.HouseNumber = dto.HouseNumber.Trim();

        if (dto.IsDefault == true)
        {
            await ClearDefaultAsync(address.UserId, address.Id);
            address.IsDefault = true;
        }

        await _db.SaveChangesAsync();
        return address.ToDto();
    }

    [HttpPut("{id:int}/default")]
    public async Task<ActionResult<AddressDto>> SetDefault(int id)
    {
        var address = await _db.Addresses.FindAsync(id);
        if (address == null) return NotFound(new { message = "Address not found." });

        await ClearDefaultAsync(address.UserId, address.Id);
        address.IsDefault = true;
        await _db.SaveChangesAsync();
        return address.ToDto();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var address = await _db.Addresses.FindAsync(id);
        if (address == null) return NotFound(new { message = "Address not found." });

        var wasDefault = address.IsDefault == true;
        var userId = address.UserId;

        _db.Addresses.Remove(address);
        await _db.SaveChangesAsync();

        // keep one default address if the user still has any
        if (wasDefault)
        {
            var next = await _db.Addresses.Where(a => a.UserId == userId).OrderBy(a => a.Id).FirstOrDefaultAsync();
            if (next != null)
            {
                next.IsDefault = true;
                await _db.SaveChangesAsync();
            }
        }

        return NoContent();
    }

    private async Task ClearDefaultAsync(int userId, int? exceptId)
    {
        var others = await _db.Addresses
            .Where(a => a.UserId == userId && a.IsDefault == true && (exceptId == null || a.Id != exceptId))
            .ToListAsync();

        foreach (var a in others) a.IsDefault = false;
    }
}
