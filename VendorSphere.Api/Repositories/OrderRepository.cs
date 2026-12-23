using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Domain;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public class OrderRepository(VendorSphereDbContext context) : RepositoryBase(context), IOrderRepository
{
    public Task<PurchaseOrder?> GetByIdDetailedAsync(int id, CancellationToken ct) =>
        Db.PurchaseOrders
            .Include(o => o.Vendor)
            .Include(o => o.Polines).ThenInclude(l => l.Product)
            .Include(o => o.Polines).ThenInclude(l => l.Deliveries)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<(List<PurchaseOrder> Items, int Total)> SearchAsync(OrderQuery query, DateOnly today, CancellationToken ct)
    {
        var q = Db.PurchaseOrders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = q.Where(o => o.Ponumber.Contains(s) || o.Vendor.Name.Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(o => o.Status == query.Status);
        if (query.VendorId is int vendorId)
            q = q.Where(o => o.VendorId == vendorId);
        if (query.Overdue == true)
            q = q.Where(o => (o.Status == OrderStatus.Pending || o.Status == OrderStatus.PartiallyDelivered)
                             && o.ExpectedDate < today);

        var total = await q.CountAsync(ct);
        var items = await q
            .Include(o => o.Vendor)
            .Include(o => o.Polines).ThenInclude(l => l.Deliveries)
            .AsSplitQuery()
            .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<int> CountWithPrefixAsync(string prefix, CancellationToken ct) =>
        Db.PurchaseOrders.CountAsync(o => o.Ponumber.StartsWith(prefix), ct);

    public void Add(PurchaseOrder order) => Db.PurchaseOrders.Add(order);

    public Task<Dictionary<string, int>> CountByStatusAsync(CancellationToken ct) =>
    Db.PurchaseOrders
        .GroupBy(o => o.Status)
        .Select(g => new { Status = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

    public async Task<decimal> SumValueAsync(CancellationToken ct) =>
        await Db.Polines
            .Where(l => l.PurchaseOrder.Status != OrderStatus.Cancelled)
            .SumAsync(l => (decimal?)(l.Quantity * l.UnitPrice), ct) ?? 0m;
}