using Moq;
using VendorSphere.Api.Domain.Scoring;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Services;

namespace VendorSphere.Tests;

public class EvaluationServiceTests
{
    private readonly Mock<IEvaluationRepository> _evals = new();
    private readonly Mock<IVendorRepository> _vendors = new();
    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<ISettingsService> _settings = new();
    private readonly EvaluationService _sut;

    public EvaluationServiceTests()
    {
        var engine = new ScoringEngine(
            [new DeliveryScoreCalculator(), new QualityScoreCalculator(), new PricingScoreCalculator()]);
        _sut = new EvaluationService(_evals.Object, _vendors.Object, _products.Object, _settings.Object, engine);

        _vendors.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Vendor { Id = 1, Name = "SteelCore" });
        _settings.Setup(s => s.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new SettingsDto(40, 40, 20, 3));
        _products.Setup(r => r.GetActiveOffersAsync(1, null, It.IsAny<CancellationToken>()))
                 .ReturnsAsync(new List<VendorProduct> { new() { ProductId = 5, Price = 100m } });
        _products.Setup(r => r.GetLowestActivePricesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(new Dictionary<int, decimal> { [5] = 80m });
    }

    // Every delivery is on time, 10 inspected, none rejected
    private void GivenHistory(int completedOrders, int deliveries)
    {
        _evals.Setup(r => r.CountCompletedOrdersAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(completedOrders);
        var list = Enumerable.Range(0, deliveries).Select(_ => new Delivery
        {
            DeliveryDate = new DateOnly(2026, 12, 1),
            InspectedQty = 10,
            RejectedQty = 0,
            Poline = new Poline { PurchaseOrder = new PurchaseOrder { ExpectedDate = new DateOnly(2026, 12, 1) } }
        }).ToList();
        _evals.Setup(r => r.GetDeliveriesOfCompletedOrdersAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(list);
    }

    [Fact]
    public async Task Rated_IsSavedToHistory()
    {
        GivenHistory(completedOrders: 3, deliveries: 4);

        var dto = await _sut.EvaluateAsync(1, CancellationToken.None);

        Assert.Equal(96m, dto.Overall);                 // 100*0.4 + 100*0.4 + 80*0.2
        Assert.Equal(VendorClass.Excellent, dto.Class);
        _evals.Verify(r => r.Add(It.IsAny<Evaluation>()), Times.Once);
        _evals.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task NotRated_IsNotSaved()
    {
        GivenHistory(completedOrders: 1, deliveries: 2);

        var dto = await _sut.EvaluateAsync(1, CancellationToken.None);

        Assert.Equal(VendorClass.NotYetRated, dto.Class);
        _evals.Verify(r => r.Add(It.IsAny<Evaluation>()), Times.Never);
    }

    [Fact]
    public async Task UnknownVendor_ThrowsNotFound() =>
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.EvaluateAsync(99, CancellationToken.None));
}