using VendorSphere.Api.Domain;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Repositories;

namespace VendorSphere.Api.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(CancellationToken ct);
}

public class DashboardService(IVendorRepository vendors, IOrderRepository orders, IClock clock) : IDashboardService
{
    public async Task<DashboardDto> GetAsync(CancellationToken ct)
    {
        var today = clock.Today;

        var (totalVendors, activeVendors) = await vendors.CountAsync(ct);
        var byStatus = await orders.CountByStatusAsync(ct);
        var value = await orders.SumValueAsync(ct);
        var (recent, _) = await orders.SearchAsync(new OrderQuery { PageSize = 5 }, today, ct);
        var (overdue, overdueCount) = await orders.SearchAsync(new OrderQuery { Overdue = true, PageSize = 5 }, today, ct);

        int Count(string status) => byStatus.GetValueOrDefault(status);

        return new DashboardDto(
            totalVendors, activeVendors, totalVendors - activeVendors,
            byStatus.Values.Sum(), Count(OrderStatus.Pending), Count(OrderStatus.PartiallyDelivered),
            Count(OrderStatus.Completed), Count(OrderStatus.Cancelled),
            overdueCount, value,
            recent.Select(o => o.ToListItem(today)).ToList(),
            overdue.Select(o => o.ToListItem(today)).ToList());
    }
}