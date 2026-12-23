using VendorSphere.Api.Dtos;

namespace VendorSphere.Api.Services;

public interface IProductService
{
    Task<PagedResult<ProductListItemDto>> SearchAsync(ProductQuery query, CancellationToken ct);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct);
    Task<ProductDto> GetAsync(int id, CancellationToken ct);
    Task<ProductDto> CreateAsync(ProductRequest request, CancellationToken ct);
    Task<ProductDto> UpdateAsync(int id, ProductRequest request, CancellationToken ct);
    Task SetActiveAsync(int id, bool isActive, CancellationToken ct);

    Task<IReadOnlyList<VendorOfferDto>> GetOffersByVendorAsync(int vendorId, CancellationToken ct);
}