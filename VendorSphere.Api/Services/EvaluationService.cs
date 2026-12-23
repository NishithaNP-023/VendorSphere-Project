using VendorSphere.Api.Domain.Scoring;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Repositories;

namespace VendorSphere.Api.Services;

public class EvaluationService(
    IEvaluationRepository evaluations,
    IVendorRepository vendors,
    IProductRepository products,
    ISettingsService settingsService,
    ScoringEngine engine) : IEvaluationService
{
    public async Task<ScoreDto> EvaluateAsync(int vendorId, CancellationToken ct)
    {
        var vendor = await vendors.GetByIdAsync(vendorId, ct)
                     ?? throw new NotFoundException("Vendor not found.");

        var settings = await settingsService.GetAsync(ct);
        var weights = new Weights(settings.DeliveryWeight, settings.QualityWeight, settings.PricingWeight);

        var result = engine.Evaluate(await BuildInputAsync(vendorId, ct), weights, settings.MinCompletedOrders);

        if (result.IsRated)
        {
            evaluations.Add(result.ToEntity(vendorId, DateTime.Now));
            await evaluations.SaveChangesAsync(ct);
        }
        return result.ToDto(vendor, weights);
    }

    public async Task<IReadOnlyList<ScoreDto>> EvaluateAllAsync(CancellationToken ct)
    {
        var (active, _) = await vendors.SearchAsync(new VendorQuery { IsActive = true, PageSize = 100 }, ct);

        var results = new List<ScoreDto>();
        foreach (var vendor in active)
            results.Add(await EvaluateAsync(vendor.Id, ct));
        return results;
    }

    public async Task<IReadOnlyList<ScoreboardRowDto>> GetScoreboardAsync(CancellationToken ct)
    {
        var (all, _) = await vendors.SearchAsync(new VendorQuery { PageSize = 100 }, ct);
        var latest = (await evaluations.GetLatestPerVendorAsync(ct))
            .GroupBy(e => e.VendorId)
            .ToDictionary(g => g.Key, g => g.First());

        return all
            .Select(v => latest.TryGetValue(v.Id, out var e)
                ? new ScoreboardRowDto(v.Id, v.VendorCode, v.Name, v.IsActive, e.Class,
                    e.OverallScore, e.DeliveryScore, e.QualityScore, e.PricingScore, e.EvaluatedAt)
                : new ScoreboardRowDto(v.Id, v.VendorCode, v.Name, v.IsActive, VendorClass.NotYetRated,
                    null, null, null, null, null))
            .OrderByDescending(r => r.Overall ?? -1)
            .ThenBy(r => r.VendorName)
            .ToList();
    }

    public async Task<IReadOnlyList<EvaluationHistoryDto>> GetHistoryAsync(int vendorId, CancellationToken ct)
    {
        _ = await vendors.GetByIdAsync(vendorId, ct) ?? throw new NotFoundException("Vendor not found.");
        return (await evaluations.GetHistoryAsync(vendorId, ct)).Select(e => e.ToHistoryDto()).ToList();
    }

    private async Task<ScoringInput> BuildInputAsync(int vendorId, CancellationToken ct)
    {
        var completedOrders = await evaluations.CountCompletedOrdersAsync(vendorId, ct);
        var deliveries = await evaluations.GetDeliveriesOfCompletedOrdersAsync(vendorId, ct);
        var offers = await products.GetActiveOffersAsync(vendorId, null, ct);
        var lowest = await products.GetLowestActivePricesAsync(offers.Select(o => o.ProductId).ToList(), ct);

        return new ScoringInput(
            completedOrders,
            deliveries.Select(d => new DeliveryFact(
                d.DeliveryDate, d.Poline.PurchaseOrder.ExpectedDate, d.InspectedQty, d.RejectedQty)).ToList(),
            offers.Select(o => new PriceFact(
                o.Price, Math.Min(o.Price, lowest.GetValueOrDefault(o.ProductId, o.Price)))).ToList());
    }
}