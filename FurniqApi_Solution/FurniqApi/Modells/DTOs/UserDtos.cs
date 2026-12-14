using System.ComponentModel.DataAnnotations;

namespace valami_01.Modells.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = "user";
    public DateTime? RegistrationDate { get; set; }
}

public class UserDetailDto : UserDto
{
    public List<AddressDto> Addresses { get; set; } = new();
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public int ReviewCount { get; set; }
    public int CartItemCount { get; set; }
}

public class AddUserDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Phone { get; set; }

    /// <summary>"user" (default) or "admin". Ignored by POST api/User/register.</summary>
    public string? Role { get; set; }
}

public class UpdateUserDto
{
    [StringLength(100)]
    public string? Name { get; set; }

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    public string? Role { get; set; }
}

public class LoginDto
{
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class ChangePasswordDto
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string NewPassword { get; set; } = string.Empty;
}
