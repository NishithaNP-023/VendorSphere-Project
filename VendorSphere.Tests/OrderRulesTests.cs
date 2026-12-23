using VendorSphere.Api.Domain;
using VendorSphere.Api.Models;

namespace VendorSphere.Tests;

public class OrderRulesTests
{
    private static readonly DateOnly Today = new(2026, 12, 15);

    [Theory]
    [InlineData("Pending", -1, true)]
    [InlineData("PartiallyDelivered", -1, true)]
    [InlineData("Pending", 0, false)]
    [InlineData("Pending", 3, false)]
    [InlineData("Completed", -10, false)]
    [InlineData("Cancelled", -10, false)]
    public void IsOverdue_FollowsStatusAndDate(string status, int daysFromToday, bool expected) =>
        Assert.Equal(expected, OrderRules.IsOverdue(status, Today.AddDays(daysFromToday), Today));

    [Fact]
    public void Line_100Ordered_40Then60Received_8Rejected_Leaves8Pending()
    {
        var line = new Poline
        {
            Quantity = 100,
            UnitPrice = 50000,
            Deliveries = new List<Delivery>
            {
                new() { ReceivedQty = 40, InspectedQty = 40, RejectedQty = 0 },
                new() { ReceivedQty = 60, InspectedQty = 60, RejectedQty = 8 }
            }
        };

        Assert.Equal(100, line.ReceivedQty);
        Assert.Equal(8, line.RejectedQty);
        Assert.Equal(92, line.AcceptedQty);
        Assert.Equal(8, line.PendingQty);
    }
}