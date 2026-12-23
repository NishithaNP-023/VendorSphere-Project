using VendorSphere.Api.Domain.Scoring;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Services;

public static class EvaluationMappings
{
    public static ScoreDto ToDto(this ScoreResult r, Vendor vendor, Weights weights) =>
        new(vendor.Id, vendor.Name, r.Overall, r.Class, r.CompletedOrders, r.Reason,
            r.Components.Select(c => new ScoreComponentDto(c.Key, c.Score, weights.For(c.Key), c.Detail)).ToList());

    public static Evaluation ToEntity(this ScoreResult r, int vendorId, DateTime now) => new()
    {
        VendorId = vendorId,
        DeliveryScore = r.ScoreOf(Criteria.Delivery),
        QualityScore = r.ScoreOf(Criteria.Quality),
        PricingScore = r.ScoreOf(Criteria.Pricing),
        OverallScore = r.Overall!.Value,
        Class = r.Class,
        CompletedOrders = r.CompletedOrders,
        EvaluatedAt = now
    };

    public static EvaluationHistoryDto ToHistoryDto(this Evaluation e) =>
        new(e.Id, e.EvaluatedAt, e.DeliveryScore, e.QualityScore, e.PricingScore, e.OverallScore, e.Class, e.CompletedOrders);
}