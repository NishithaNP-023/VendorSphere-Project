
using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public class LoginRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record LoginResponse(
    string Token,
    string Username,
    string Role,
    int? OrganizationId
);
