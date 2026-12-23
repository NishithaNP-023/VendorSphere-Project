using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public record OrganizationDto(int Id, string Name, bool IsActive, DateTime? CreatedAt);

public class CreateOrganizationRequest
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;

    [Required, RegularExpression(@"^[A-Za-z0-9_.]{3,30}$",
        ErrorMessage = "Admin username must be 3 to 30 letters, digits, dots or underscores.")]
    public string AdminUsername { get; set; } = string.Empty;

    [Required] public string AdminPassword { get; set; } = string.Empty;
}