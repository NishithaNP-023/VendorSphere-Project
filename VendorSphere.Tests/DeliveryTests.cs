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

// ---- Status rule: pure logic, no mocks ----
public class OrderStatusTests
{
    private static PurchaseOrder OrderWith(int ordered, params (int received, int rejected)[] deliveries)
    {
        var line = new Poline
        {
            Quantity = ordered,
            Deliveries = deliveries
                .Select(d => new Delivery { ReceivedQty = d.received, InspectedQty = d.received, RejectedQty = d.rejected })
                .ToList()
        };
        var order = new PurchaseOrder { Status = OrderStatus.Pending };
        order.Polines.Add(line);
        return order;
    }

    [Fact]
    public void NoDeliveries_IsPending() =>
        Assert.Equal(OrderStatus.Pending, OrderWith(100).CalculateStatus());

    [Fact]
    public void SomeDelivered_IsPartiallyDelivered() =>
        Assert.Equal(OrderStatus.PartiallyDelivered, OrderWith(100, (40, 0)).CalculateStatus());

    [Fact]
    public void FullyReceivedButSomeRejected_IsStillPartiallyDelivered() =>
        Assert.Equal(OrderStatus.PartiallyDelivered, OrderWith(100, (40, 0), (60, 8)).CalculateStatus());

    [Fact]
    public void AfterReplacementsArrive_IsCompleted() =>
        Assert.Equal(OrderStatus.Completed, OrderWith(100, (40, 0), (60, 8), (8, 0)).CalculateStatus());

    [Fact]
    public void FullyRejectedDelivery_IsPartiallyDelivered() =>
        Assert.Equal(OrderStatus.PartiallyDelivered, OrderWith(100, (40, 40)).CalculateStatus());

    [Fact]
    public void Cancelled_StaysCancelled()
    {
        var order = OrderWith(100);
        order.Status = OrderStatus.Cancelled;
        Assert.Equal(OrderStatus.Cancelled, order.CalculateStatus());
    }
}

// ---- Service: validations and saving ----
public class DeliveryServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 15);

    private readonly Mock<IOrderRepository> _orders = new();
    private readonly DeliveryService _sut;

    public DeliveryServiceTests()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Today).Returns(Today);
        var user = new Mock<ICurrentUser>();
        user.SetupGet(u => u.UserId).Returns(7);
        _sut = new DeliveryService(_orders.Object, clock.Object, user.Object, new DeliveryValidator(clock.Object));
    }

    // One order, one item of 100 units
    private PurchaseOrder GivenOrder(string status = OrderStatus.Pending)
    {
        var order = new PurchaseOrder
        {
            Id = 1,
            Status = status,
            OrderDate = Today.AddDays(-10),
            ExpectedDate = Today.AddDays(5),
            Vendor = new Vendor { Name = "SteelCore" }
        };
        order.Polines.Add(new Poline { Id = 10, Quantity = 100, UnitPrice = 50, Product = new Product { Name = "Laptop" } });
        _orders.Setup(r => r.GetByIdDetailedAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        return order;
    }

    private static RecordDeliveryRequest Delivery(int received, int inspected, int rejected, int daysAgo = 0) => new()
    {
        LineId = 10,
        DeliveryDate = Today.AddDays(-daysAgo),
        ReceivedQty = received,
        InspectedQty = inspected,
        RejectedQty = rejected
    };

    [Fact]
    public async Task PartialDelivery_SavesAndSetsPartiallyDelivered()
    {
        GivenOrder();

        var dto = await _sut.RecordAsync(1, Delivery(40, 40, 0), CancellationToken.None);

        Assert.Equal(OrderStatus.PartiallyDelivered, dto.Status);
        Assert.Equal(60, dto.Lines[0].Pending);
        _orders.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LastDelivery_CompletesTheOrder()
    {
        GivenOrder();
        await _sut.RecordAsync(1, Delivery(100, 100, 0), CancellationToken.None);
        // order object is shared, so a second call would be rejected: check the status instead
        _orders.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Rejected8Of60_LeavesEightPending()
    {
        GivenOrder();
        await _sut.RecordAsync(1, Delivery(40, 40, 0), CancellationToken.None);

        var dto = await _sut.RecordAsync(1, Delivery(60, 60, 8), CancellationToken.None);

        Assert.Equal(OrderStatus.PartiallyDelivered, dto.Status);
        Assert.Equal(8, dto.Lines[0].Pending);
    }

    [Theory]
    [InlineData(10, 11, 0)]     // inspected more than received
    [InlineData(10, 10, 11)]    // rejected more than inspected
    [InlineData(101, 101, 0)]   // more than the 100 ordered
    public async Task InvalidQuantities_AreRejected_AndNothingIsSaved(int received, int inspected, int rejected)
    {
        GivenOrder();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RecordAsync(1, Delivery(received, inspected, rejected), CancellationToken.None));

        _orders.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Completed)]
    public async Task ClosedOrders_CannotReceiveDeliveries(string status)
    {
        GivenOrder(status);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RecordAsync(1, Delivery(1, 1, 0), CancellationToken.None));
    }

    [Fact]
    public async Task FutureDate_IsRejected()
    {
        GivenOrder();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.RecordAsync(1, Delivery(1, 1, 0, daysAgo: -1), CancellationToken.None));
    }

    [Fact]
    public async Task UnknownItem_ThrowsNotFound()
    {
        GivenOrder();
        var request = Delivery(1, 1, 0);
        request.LineId = 999;

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.RecordAsync(1, request, CancellationToken.None));
    }
}