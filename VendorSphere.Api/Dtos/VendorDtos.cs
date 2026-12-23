using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public record VendorDto(int Id, string VendorCode, string Name, string? Category,
    string? ContactPerson, string? Email, string? Phone, string? Address, bool IsActive);

// Shared fields for create and update (the vendor code is fixed after creation)
public abstract class VendorDetailsRequest
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Category { get; set; } = string.Empty;
    [Required, StringLength(100)] public string ContactPerson { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = string.Empty;
    [Required, RegularExpression(@"^[0-9+\-\s]{7,15}$", ErrorMessage = "Phone must be 7 to 15 digits.")]
    public string Phone { get; set; } = string.Empty;
    [StringLength(250)] public string? Address { get; set; }
}

public class CreateVendorRequest : VendorDetailsRequest
{
    [Required, RegularExpression(@"^[A-Za-z0-9\-]{2,20}$",
        ErrorMessage = "Vendor code must be 2 to 20 letters, digits or hyphens.")]
    public string VendorCode { get; set; } = string.Empty;
}

public class UpdateVendorRequest : VendorDetailsRequest { }

public class VendorQuery : PagedQuery
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public bool? IsActive { get; set; }
}

