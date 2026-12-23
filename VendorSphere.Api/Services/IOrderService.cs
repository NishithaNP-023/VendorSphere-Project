using VendorSphere.Api.Dtos;

namespace VendorSphere.Api.Services;

public interface IOrderService
{
    Task<PagedResult<OrderListItemDto>> SearchAsync(OrderQuery query, CancellationToken ct);
    Task<OrderDto> GetAsync(int id, CancellationToken ct);
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct);
    Task<OrderDto> CancelAsync(int id, CancellationToken ct);
}