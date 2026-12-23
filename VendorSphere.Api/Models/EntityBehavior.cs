using VendorSphere.Api.Domain;

namespace VendorSphere.Api.Models;

public partial class Poline
{
    public int ReceivedQty => Deliveries.Sum(d => d.ReceivedQty);
    public int RejectedQty => Deliveries.Sum(d => d.RejectedQty);
    public int AcceptedQty => ReceivedQty - RejectedQty;
    public int PendingQty => Math.Max(0, Quantity - AcceptedQty);
    public decimal LineTotal => Quantity * UnitPrice;
}

public partial class PurchaseOrder
{
    public decimal Total => Polines.Sum(l => l.LineTotal);
    public bool IsOverdue(DateOnly today) => OrderRules.IsOverdue(Status, ExpectedDate, today);
    public string CalculateStatus()
    {
        if (Status == OrderStatus.Cancelled) return Status;
        if (Polines.All(l => l.PendingQty == 0)) return OrderStatus.Completed;
        if (Polines.Any(l => l.Deliveries.Count > 0)) return OrderStatus.PartiallyDelivered;
        return OrderStatus.Pending;
    }
}

