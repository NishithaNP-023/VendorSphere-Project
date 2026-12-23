using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public record PriorityDto(string Name, string Description);

public record RankedVendorDto(int Rank, int VendorId, string VendorCode, string VendorName, decimal UnitPrice,
    decimal Total, int LeadTimeDays, DateOnly ArrivalDate, bool MeetsDeadline, string Class, decimal? Overall,
    IReadOnlyList<string> Reasons);

public record RecommendationDto(int ProductId, string ProductName, int Quantity, DateOnly NeedByDate,
    string Priority, string PriorityDescription, IReadOnlyList<RankedVendorDto> Options);

public class RecommendationRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a product.")] public int ProductId { get; set; }
    [Range(1, 1_000_000, ErrorMessage = "Quantity must be between 1 and 1,000,000.")] public int Quantity { get; set; }
    public DateOnly NeedByDate { get; set; }
    [Required] public string Priority { get; set; } = "Balanced";
}