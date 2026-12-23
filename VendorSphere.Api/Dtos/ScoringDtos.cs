using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public record ScoreComponentDto(string Name, decimal Score, int Weight, string Detail);

public record ScoreDto(int VendorId, string VendorName, decimal? Overall, string Class, int CompletedOrders,
    string? Reason, IReadOnlyList<ScoreComponentDto> Components);

public record ScoreboardRowDto(int VendorId, string VendorCode, string VendorName, bool IsActive, string Class,
    decimal? Overall, decimal? Delivery, decimal? Quality, decimal? Pricing, DateTime? EvaluatedAt);

public record EvaluationHistoryDto(int Id, DateTime EvaluatedAt, decimal Delivery, decimal Quality,
    decimal Pricing, decimal Overall, string Class, int CompletedOrders);

public record SettingsDto(int DeliveryWeight, int QualityWeight, int PricingWeight, int MinCompletedOrders);

public class UpdateSettingsRequest
{
    [Range(0, 100, ErrorMessage = "Delivery weight must be between 0 and 100.")] public int DeliveryWeight { get; set; }
    [Range(0, 100, ErrorMessage = "Quality weight must be between 0 and 100.")] public int QualityWeight { get; set; }
    [Range(0, 100, ErrorMessage = "Pricing weight must be between 0 and 100.")] public int PricingWeight { get; set; }
    [Range(1, 50, ErrorMessage = "Minimum completed orders must be between 1 and 50.")] public int MinCompletedOrders { get; set; }
}