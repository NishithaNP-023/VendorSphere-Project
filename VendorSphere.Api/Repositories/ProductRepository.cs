using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public class ProductRepository(VendorSphereDbContext context) : RepositoryBase(context), IProductRepository
{
    public Task<Product?> GetByIdWithOffersAsync(int id, CancellationToken ct) =>
        Db.Products
            .Include(p => p.VendorProducts).ThenInclude(o => o.Vendor)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<(List<Product> Items, int Total)> SearchAsync(ProductQuery query, CancellationToken ct)
    {
        var q = Db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = int.TryParse(s, out var id)
                ? q.Where(p => p.Id == id || p.Name.Contains(s))
                : q.Where(p => p.Name.Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(query.Category))
            q = q.Where(p => p.Category == query.Category);
        if (query.IsActive is bool active)
            q = q.Where(p => p.IsActive == active);
        if (query.VendorId is int vendorId)
            q = q.Where(p => p.VendorProducts.Any(o => o.VendorId == vendorId && o.IsActive));

        var total = await q.CountAsync(ct);
        var items = await q
            .Include(p => p.VendorProducts.Where(o => o.IsActive))
            .OrderBy(p => p.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<List<string>> GetCategoriesAsync(CancellationToken ct) =>
        Db.Products.AsNoTracking()
            .Where(p => p.Category != null)
            .Select(p => p.Category!)
            .Distinct().OrderBy(c => c)
            .ToListAsync(ct);

    public Task<bool> NameExistsAsync(string name, int? excludeId, CancellationToken ct) =>
        Db.Products.AnyAsync(p => p.Name == name && p.Id != excludeId, ct);

    public void Add(Product product) => Db.Products.Add(product);

    public Task<List<VendorProduct>> GetActiveOffersAsync(int vendorId, IReadOnlyCollection<int>? productIds, CancellationToken ct)
    {
        var q = Db.VendorProducts.Include(o => o.Product)
            .Where(o => o.VendorId == vendorId && o.IsActive && o.Product.IsActive);
        if (productIds is not null)
            q = q.Where(o => productIds.Contains(o.ProductId));
        return q.OrderBy(o => o.Product.Name).ToListAsync(ct);
    }

    public Task<Dictionary<int, decimal>> GetLowestActivePricesAsync(IReadOnlyCollection<int> productIds, CancellationToken ct) =>
    Db.VendorProducts
        .Where(o => productIds.Contains(o.ProductId) && o.IsActive && o.Vendor.IsActive)
        .GroupBy(o => o.ProductId)
        .Select(g => new { ProductId = g.Key, Lowest = g.Min(o => o.Price) })
        .ToDictionaryAsync(x => x.ProductId, x => x.Lowest, ct);
}