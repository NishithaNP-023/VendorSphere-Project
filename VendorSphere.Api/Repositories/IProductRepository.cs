using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdWithOffersAsync(int id, CancellationToken ct);
    Task<(List<Product> Items, int Total)> SearchAsync(ProductQuery query, CancellationToken ct);
    Task<List<string>> GetCategoriesAsync(CancellationToken ct);
    Task<bool> NameExistsAsync(string name, int? excludeId, CancellationToken ct);
    void Add(Product product);
    Task SaveChangesAsync(CancellationToken ct);
    Task<List<VendorProduct>> GetActiveOffersAsync(int vendorId, IReadOnlyCollection<int>? productIds, CancellationToken ct);
    Task<Dictionary<int, decimal>> GetLowestActivePricesAsync(IReadOnlyCollection<int> productIds, CancellationToken ct);
}