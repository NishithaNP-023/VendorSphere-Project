using VendorSphere.Api.Dtos;

namespace VendorSphere.Api.Services;

public interface IDeliveryService
{
    Task<OrderDto> RecordAsync(int orderId, RecordDeliveryRequest request, CancellationToken ct);
}