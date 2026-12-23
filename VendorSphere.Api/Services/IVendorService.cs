using VendorSphere.Api.Dtos;

namespace VendorSphere.Api.Services;

public interface IVendorService
{
    Task<PagedResult<VendorDto>> SearchAsync(VendorQuery query, CancellationToken ct);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct);
    Task<VendorDto> GetAsync(int id, CancellationToken ct);
    Task<VendorDto> CreateAsync(CreateVendorRequest request, CancellationToken ct);
    Task<VendorDto> UpdateAsync(int id, UpdateVendorRequest request, CancellationToken ct);
    Task SetActiveAsync(int id, bool isActive, CancellationToken ct);
}