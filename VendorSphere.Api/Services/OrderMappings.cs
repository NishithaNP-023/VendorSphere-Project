using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Services;

public static class OrderMappings
{
    public static OrderListItemDto ToListItem(this PurchaseOrder o, DateOnly today) =>
        new(o.Id, o.Ponumber, o.VendorId, o.Vendor.Name, o.OrderDate, o.ExpectedDate, o.Status,
            o.IsOverdue(today), o.Total, o.Polines.Sum(l => l.Quantity), o.Polines.Sum(l => l.AcceptedQty));

    public static OrderDto ToDto(this PurchaseOrder o, DateOnly today) =>
        new(o.Id, o.Ponumber, o.VendorId, o.Vendor.Name, o.OrderDate, o.ExpectedDate, o.Status,
            o.IsOverdue(today), o.Total,
            o.Polines.OrderBy(l => l.Id).Select(l => l.ToDto()).ToList(),
            o.Polines.SelectMany(l => l.Deliveries.Select(d => d.ToDto(l)))
                .OrderByDescending(d => d.DeliveryDate).ThenByDescending(d => d.Id).ToList());

    public static OrderLineDto ToDto(this Poline l) =>
        new(l.Id, l.ProductId, l.Product.Name, l.Quantity, l.UnitPrice, l.LineTotal,
            l.ReceivedQty, l.RejectedQty, l.AcceptedQty, l.PendingQty);

    public static DeliveryDto ToDto(this Delivery d, Poline line) =>
        new(d.Id, line.Id, line.Product.Name, d.DeliveryDate, d.ReceivedQty, d.InspectedQty,
            d.RejectedQty, d.ReceivedQty - d.RejectedQty);
}