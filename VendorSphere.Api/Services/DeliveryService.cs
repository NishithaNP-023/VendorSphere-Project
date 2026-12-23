using VendorSphere.Api.Domain;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;

namespace VendorSphere.Api.Services;

public class DeliveryService(IOrderRepository orders, IClock clock, ICurrentUser currentUser, DeliveryValidator validator) : IDeliveryService
{
    public async Task<OrderDto> RecordAsync(int orderId, RecordDeliveryRequest request, CancellationToken ct)
    {
        var order = await orders.GetByIdDetailedAsync(orderId, ct)
                    ?? throw new NotFoundException("Order not found.");
        var line = order.Polines.FirstOrDefault(l => l.Id == request.LineId)
                   ?? throw new NotFoundException("That item is not part of this order.");

        validator.Validate(order, line, request);

        line.Deliveries.Add(new Delivery
        {
            DeliveryDate = request.DeliveryDate,
            ReceivedQty = request.ReceivedQty,
            InspectedQty = request.InspectedQty,
            RejectedQty = request.RejectedQty,
            RecordedByUserId = currentUser.UserId!.Value
        });
        order.Status = order.CalculateStatus();

        await orders.SaveChangesAsync(ct);
        return order.ToDto(clock.Today);
    }

}