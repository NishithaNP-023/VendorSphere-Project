using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Domain;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories
{
    public class EvaluationRepository(VendorSphereDbContext context) : RepositoryBase(context), IEvaluationRepository
    {
        public Task<int> CountCompletedOrdersAsync(int vendorId, CancellationToken ct) =>
            Db.PurchaseOrders.CountAsync(o => o.VendorId == vendorId && o.Status == OrderStatus.Completed, ct);

        public Task<List<Delivery>> GetDeliveriesOfCompletedOrdersAsync(int vendorId, CancellationToken ct) =>
            Db.Deliveries.AsNoTracking()
                .Include(d => d.Poline).ThenInclude(l => l.PurchaseOrder)
                .Where(d => d.Poline.PurchaseOrder.VendorId == vendorId
                         && d.Poline.PurchaseOrder.Status == OrderStatus.Completed)
                .ToListAsync(ct);

        public Task<List<Evaluation>> GetLatestPerVendorAsync(CancellationToken ct) =>
            Db.Evaluations.AsNoTracking()
                .Where(e => e.EvaluatedAt == Db.Evaluations.Where(x => x.VendorId == e.VendorId).Max(x => x.EvaluatedAt))
                .ToListAsync(ct);

        public Task<List<Evaluation>> GetHistoryAsync(int vendorId, CancellationToken ct) =>
            Db.Evaluations.AsNoTracking()
                .Where(e => e.VendorId == vendorId)
                .OrderByDescending(e => e.EvaluatedAt)
                .ToListAsync(ct);

        public void Add(Evaluation evaluation) => Db.Evaluations.Add(evaluation);
    }
}
