using VendorSphere.Api.Domain.Recommendation;
using VendorSphere.Api.Domain.Scoring;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;

namespace VendorSphere.Api.Services;

public interface IRecommendationService
{
    IReadOnlyList<PriorityDto> GetPriorities();
    Task<RecommendationDto> RecommendAsync(RecommendationRequest request, CancellationToken ct);
}

public class RecommendationService(
    IProductRepository products,
    IEvaluationRepository evaluations,
    IEnumerable<IRankingStrategy> strategies,
    IClock clock) : IRecommendationService
{
    public IReadOnlyList<PriorityDto> GetPriorities() =>
        strategies.Select(s => new PriorityDto(s.Name, s.Description)).ToList();

    public async Task<RecommendationDto> RecommendAsync(RecommendationRequest request, CancellationToken ct)
    {
        var today = clock.Today;

        ValidateNeedByDate(request, today);

        var strategy = GetStrategy(request.Priority);

        var product = await LoadActiveProductAsync(request.ProductId, ct);

        var offers = GetActiveOffers(product);

        var latest = await GetLatestEvaluationsAsync(ct);

        var candidates = CreateCandidates(offers, latest, request, today);

        var cheapest = GetCheapestPrice(offers);

        var options = CreateOptions(strategy, candidates, offers, latest, request, today, cheapest);

        return new RecommendationDto(product.Id, product.Name, request.Quantity, request.NeedByDate,
            strategy.Name, strategy.Description, options);
    }

    private static void ValidateNeedByDate(RecommendationRequest request, DateOnly today)
    {
        if (request.NeedByDate < today)
            throw new BusinessRuleException("Need-by date cannot be in the past.");
    }

    private IRankingStrategy GetStrategy(string priority)
    {
        return strategies.FirstOrDefault(strategy => strategy.Name == priority)
               ?? throw new BusinessRuleException($"Unknown priority '{priority}'.");
    }

    private async Task<Product> LoadActiveProductAsync(int productId, CancellationToken ct)
    {
        var product = await products.GetByIdWithOffersAsync(productId, ct)
                      ?? throw new NotFoundException("Product not found.");

        if (!product.IsActive)
            throw new BusinessRuleException("This product is inactive.");

        return product;
    }

    private static List<VendorProduct> GetActiveOffers(Product product)
    {
        return product.VendorProducts.Where(offer => offer.IsActive && offer.Vendor.IsActive).ToList();
    }

    private async Task<Dictionary<int, Evaluation>> GetLatestEvaluationsAsync(CancellationToken ct)
    {
        return (await evaluations.GetLatestPerVendorAsync(ct))
            .GroupBy(evaluation => evaluation.VendorId)
            .ToDictionary(group => group.Key, group => group.First());
    }

    private static List<Candidate> CreateCandidates(List<VendorProduct> offers, Dictionary<int, Evaluation> latest, RecommendationRequest request, DateOnly today)
    {
        return offers.Select(offer => new Candidate(
            offer.VendorId,
            offer.Price,
            offer.LeadTimeDays,
            today.AddDays(offer.LeadTimeDays) <= request.NeedByDate,
            latest.TryGetValue(offer.VendorId, out var rating) ? rating.OverallScore : null
        )).ToList();
    }

    private static decimal GetCheapestPrice(List<VendorProduct> offers)
    {
        return offers.Count == 0 ? 0m : offers.Min(offer => offer.Price);
    }

    private static List<RankedVendorDto> CreateOptions(IRankingStrategy strategy, List<Candidate> candidates, List<VendorProduct> offers, Dictionary<int, Evaluation> latest, RecommendationRequest request, DateOnly today, decimal cheapest)
    {
        return strategy.Sort(candidates)
            .Select((candidate, index) => ToDto(
                index + 1,
                candidate,
                offers.First(offer => offer.VendorId == candidate.VendorId),
                latest.GetValueOrDefault(candidate.VendorId),
                request,
                today,
                cheapest))
            .ToList();
    }


    private static RankedVendorDto ToDto(int rank, Candidate candidate, VendorProduct offer, Evaluation? rating,RecommendationRequest request, DateOnly today, decimal cheapest)
    {
        var arrival = today.AddDays(candidate.LeadTimeDays);

        var reasons = new List<string>
        {
            rating is null
                ? "Not yet rated, so there is no score to compare."
                : $"Score {rating.OverallScore:0.##} ({rating.Class}).",
            candidate.MeetsDeadline
                ? $"Arrives in about {candidate.LeadTimeDays} days ({arrival:dd MMM}), before the need-by date."
                : $"Would arrive about {arrival:dd MMM}, after the need-by date ({request.NeedByDate:dd MMM}).",
            candidate.UnitPrice == cheapest
                ? "Lowest price among the options."
                : $"Costs {candidate.UnitPrice - cheapest:0.##} more per unit than the cheapest option."
        };

        return new RankedVendorDto(rank, offer.VendorId, offer.Vendor.VendorCode, offer.Vendor.Name,
            offer.Price, offer.Price * request.Quantity, candidate.LeadTimeDays, arrival, candidate.MeetsDeadline,
            rating?.Class ?? VendorClass.NotYetRated, rating?.OverallScore, reasons);
    }
}