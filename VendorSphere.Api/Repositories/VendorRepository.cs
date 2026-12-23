using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public class VendorRepository(VendorSphereDbContext context) : RepositoryBase(context), IVendorRepository
{
    public Task<Vendor?> GetByIdAsync(int id, CancellationToken ct) =>
        Db.Vendors.FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<(List<Vendor> Items, int Total)> SearchAsync(VendorQuery query, CancellationToken ct)
    {
        var q = Db.Vendors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = int.TryParse(s, out var id)
                ? q.Where(v => v.Id == id || v.Name.Contains(s) || v.VendorCode.Contains(s))
                : q.Where(v => v.Name.Contains(s) || v.VendorCode.Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(query.Category))
            q = q.Where(v => v.Category == query.Category);
        if (query.IsActive is bool active)
            q = q.Where(v => v.IsActive == active);

        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(v => v.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<List<string>> GetCategoriesAsync(CancellationToken ct) =>
        Db.Vendors.AsNoTracking()
            .Where(v => v.Category != null)
            .Select(v => v.Category!)
            .Distinct().OrderBy(c => c)
            .ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        Db.Vendors.AnyAsync(v => v.VendorCode == code, ct);

    public void Add(Vendor vendor) => Db.Vendors.Add(vendor);

    public Task<List<Vendor>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
    Db.Vendors
        .Where(v => ids.Contains(v.Id))
        .ToListAsync(ct);

    public async Task<(int Total, int Active)> CountAsync(CancellationToken ct) =>
    (await Db.Vendors.CountAsync(ct), await Db.Vendors.CountAsync(v => v.IsActive, ct));
}