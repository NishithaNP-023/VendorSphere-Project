using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public record UserDto(int Id, string Username, string Role, bool IsActive);

public class CreateUserRequest
{
    [Required, RegularExpression(@"^[A-Za-z0-9_.]{3,30}$",
        ErrorMessage = "Username must be 3 to 30 letters, digits, dots or underscores.")]
    public string Username { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    [Required] public string Password { get; set; } = string.Empty;
}