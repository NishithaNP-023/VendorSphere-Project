using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public interface IOrderRepository
{
    Task<PurchaseOrder?> GetByIdDetailedAsync(int id, CancellationToken ct);
    Task<(List<PurchaseOrder> Items, int Total)> SearchAsync(OrderQuery query, DateOnly today, CancellationToken ct);
    Task<int> CountWithPrefixAsync(string prefix, CancellationToken ct);
    void Add(PurchaseOrder order);
    Task SaveChangesAsync(CancellationToken ct);
    Task<Dictionary<string, int>> CountByStatusAsync(CancellationToken ct);
    Task<decimal> SumValueAsync(CancellationToken ct);
}