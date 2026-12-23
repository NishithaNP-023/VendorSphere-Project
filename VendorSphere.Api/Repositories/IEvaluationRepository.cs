using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Domain;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public interface IEvaluationRepository
{
    Task<int> CountCompletedOrdersAsync(int vendorId, CancellationToken ct);
    Task<List<Delivery>> GetDeliveriesOfCompletedOrdersAsync(int vendorId, CancellationToken ct);
    Task<List<Evaluation>> GetLatestPerVendorAsync(CancellationToken ct);
    Task<List<Evaluation>> GetHistoryAsync(int vendorId, CancellationToken ct);
    void Add(Evaluation evaluation);
    Task SaveChangesAsync(CancellationToken ct);
}

