using Moq;
using VendorSphere.Api.Domain.Recommendation;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Services;

namespace VendorSphere.Tests;

public class RecommendationServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 21);

    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<IEvaluationRepository> _evals = new();
    private readonly RecommendationService _sut;

    public RecommendationServiceTests()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Today).Returns(Today);
        _sut = new RecommendationService(_products.Object, _evals.Object,
            [new BalancedRanking(), new UrgentRanking(), new LowestCostRanking()], clock.Object);

        // Vendor 1: rated 90, 10 days.  Vendor 2: not rated, 3 days.  Vendor 3: inactive.
        var product = new Product
        {
            Id = 5,
            Name = "Pump",
            IsActive = true,
            VendorProducts = new List<VendorProduct>
            {
                new() { VendorId = 1, Price = 100m, LeadTimeDays = 10, IsActive = true, Vendor = new Vendor { Id = 1, VendorCode = "V1", Name = "One", IsActive = true } },
                new() { VendorId = 2, Price = 150m, LeadTimeDays = 3, IsActive = true, Vendor = new Vendor { Id = 2, VendorCode = "V2", Name = "Two", IsActive = true } },
                new() { VendorId = 3, Price = 50m, LeadTimeDays = 1, IsActive = true, Vendor = new Vendor { Id = 3, VendorCode = "V3", Name = "Three", IsActive = false } }
            }
        };
        _products.Setup(r => r.GetByIdWithOffersAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _evals.Setup(r => r.GetLatestPerVendorAsync(It.IsAny<CancellationToken>()))
              .ReturnsAsync(new List<Evaluation> { new() { VendorId = 1, OverallScore = 90m, Class = "Excellent" } });
    }

    private static RecommendationRequest Request(int needInDays = 14, string priority = "Balanced") => new()
    {
        ProductId = 5,
        Quantity = 10,
        NeedByDate = Today.AddDays(needInDays),
        Priority = priority
    };

    [Fact]
    public async Task InactiveVendors_AreLeftOut()
    {
        var dto = await _sut.RecommendAsync(Request(), CancellationToken.None);

        Assert.Equal([1, 2], dto.Options.Select(o => o.VendorId).ToArray());
    }

    [Fact]
    public async Task VendorThatMissesTheDeadline_RanksBelowOneThatMeetsIt()
    {
        var dto = await _sut.RecommendAsync(Request(needInDays: 5), CancellationToken.None);   // vendor 1 needs 10 days

        Assert.Equal(2, dto.Options[0].VendorId);
        Assert.False(dto.Options[1].MeetsDeadline);
        Assert.Contains(dto.Options[1].Reasons, r => r.Contains("after the need-by date"));
    }

    [Fact]
    public async Task Total_IsPriceTimesQuantity()
    {
        var dto = await _sut.RecommendAsync(Request(), CancellationToken.None);

        Assert.Equal(1000m, dto.Options.First(o => o.VendorId == 1).Total);
    }

    [Fact]
    public async Task UnknownPriority_Throws() =>
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RecommendAsync(Request(priority: "Fast"), CancellationToken.None));

    [Fact]
    public async Task NeedByDateInThePast_Throws() =>
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RecommendAsync(Request(needInDays: -1), CancellationToken.None));
}