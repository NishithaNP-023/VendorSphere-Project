using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public record OfferDto(int VendorId, string VendorCode, string VendorName, bool VendorIsActive,
    decimal Price, int LeadTimeDays);

public record ProductListItemDto(int Id, string Name, string? Category, bool IsActive,
    int VendorCount, decimal? LowestPrice);

public record ProductDto(int Id, string Name, string? Description, string? Category, bool IsActive,
    IReadOnlyList<OfferDto> Offers);

public record VendorOfferDto(int ProductId, string ProductName, string? Category, decimal Price, int LeadTimeDays);

public class OfferRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a vendor.")] public int VendorId { get; set; }
    [Range(typeof(decimal), "0.01", "99999999", ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
    [Range(0, 365, ErrorMessage = "Lead time must be between 0 and 365 days.")]
    public int LeadTimeDays { get; set; }
}

public class ProductRequest
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
    [Required, StringLength(80)] public string Category { get; set; } = string.Empty;
    [MinLength(1, ErrorMessage = "A product needs at least one vendor.")]
    public List<OfferRequest> Offers { get; set; } = [];
}

public class ProductQuery : PagedQuery
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public bool? IsActive { get; set; }
    public int? VendorId { get; set; }
}