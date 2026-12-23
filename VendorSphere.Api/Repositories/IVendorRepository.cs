using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public interface IVendorRepository
{
    Task<Vendor?> GetByIdAsync(int id, CancellationToken ct);
    Task<(List<Vendor> Items, int Total)> SearchAsync(VendorQuery query, CancellationToken ct);
    Task<List<string>> GetCategoriesAsync(CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    void Add(Vendor vendor);
    Task SaveChangesAsync(CancellationToken ct);
    Task<List<Vendor>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    Task<(int Total, int Active)> CountAsync(CancellationToken ct);
}

