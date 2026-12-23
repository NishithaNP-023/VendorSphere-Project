using Moq;
using VendorSphere.Api.Domain;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Tests;

public class OrderServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 15);

    private readonly Mock<IOrderRepository> _orders = new();
    private readonly Mock<IVendorRepository> _vendors = new();
    private readonly Mock<IProductRepository> _products = new();
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Today).Returns(Today);
        var user = new Mock<ICurrentUser>();
        user.SetupGet(u => u.UserId).Returns(7);
        _sut = new OrderService(_orders.Object, _vendors.Object, _products.Object, clock.Object, user.Object);
    }

    private void VendorExists(bool active = true) =>
        _vendors.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Vendor { Id = 1, Name = "SteelCore", IsActive = active });

    private void VendorSupplies(params int[] productIds) =>
        _products.Setup(r => r.GetActiveOffersAsync(1, It.IsAny<IReadOnlyCollection<int>?>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(productIds.Select(id => new VendorProduct
                 {
                     VendorId = 1,
                     ProductId = id,
                     Price = 10,
                     IsActive = true,
                     Product = new Product { Id = id, Name = $"Product {id}" }
                 }).ToList());

    private static CreateOrderRequest Request(DateOnly? expected = null, params (int product, int qty, decimal price)[] lines) => new()
    {
        VendorId = 1,
        ExpectedDate = expected ?? Today.AddDays(7),
        Lines = lines.Select(l => new OrderLineRequest { ProductId = l.product, Quantity = l.qty, UnitPrice = l.price }).ToList()
    };

    [Fact]
    public async Task Create_Valid_IsPending_WithTotalAndNumber()
    {
        VendorExists();
        VendorSupplies(1, 2);
        _orders.Setup(r => r.CountWithPrefixAsync("PO-2026-", It.IsAny<CancellationToken>())).ReturnsAsync(0);

        var dto = await _sut.CreateAsync(Request(null, (1, 10, 100m), (2, 5, 50m)), CancellationToken.None);

        Assert.Equal("PO-2026-0001", dto.PONumber);
        Assert.Equal(OrderStatus.Pending, dto.Status);
        Assert.Equal(1250m, dto.Total);
        _orders.Verify(r => r.Add(It.IsAny<PurchaseOrder>()), Times.Once);
        _orders.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_ExpectedDateBeforeToday_Throws() =>
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.CreateAsync(Request(Today.AddDays(-1), (1, 1, 10m)), CancellationToken.None));

    [Fact]
    public async Task Create_SameProductTwice_Throws() =>
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.CreateAsync(Request(null, (1, 1, 10m), (1, 2, 10m)), CancellationToken.None));

    [Fact]
    public async Task Create_InactiveVendor_Throws()
    {
        VendorExists(active: false);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.CreateAsync(Request(null, (1, 1, 10m)), CancellationToken.None));
    }

    [Fact]
    public async Task Create_ProductNotSuppliedByVendor_Throws()
    {
        VendorExists();
        VendorSupplies(1);   // vendor does not supply product 2

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.CreateAsync(Request(null, (1, 1, 10m), (2, 1, 10m)), CancellationToken.None));
    }

    [Fact]
    public async Task Cancel_WithDeliveries_Throws()
    {
        var order = new PurchaseOrder { Id = 1, Status = OrderStatus.PartiallyDelivered };
        order.Polines.Add(new Poline { Deliveries = new List<Delivery> { new() { ReceivedQty = 5 } } });
        _orders.Setup(r => r.GetByIdDetailedAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.CancelAsync(1, CancellationToken.None));
    }

    [Fact]
    public async Task Cancel_WithoutDeliveries_SetsCancelled()
    {
        var order = new PurchaseOrder { Id = 1, Status = OrderStatus.Pending, Vendor = new Vendor { Name = "V" } };
        order.Polines.Add(new Poline { Product = new Product { Name = "P" } });
        _orders.Setup(r => r.GetByIdDetailedAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        var dto = await _sut.CancelAsync(1, CancellationToken.None);

        Assert.Equal(OrderStatus.Cancelled, dto.Status);
        _orders.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}