using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using System.Text.RegularExpressions;
namespace VendorSphere.Api.Services;

public class VendorService(IVendorRepository vendors) : IVendorService
{
    public async Task<PagedResult<VendorDto>> SearchAsync(VendorQuery query, CancellationToken ct)
    {
        var (items, total) = await vendors.SearchAsync(query, ct);
        return new PagedResult<VendorDto>(items.Select(vendor => vendor.ToDto()).ToList(), total, query.Page, query.PageSize);
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct) =>
        await vendors.GetCategoriesAsync(ct);

    public async Task<VendorDto> GetAsync(int id, CancellationToken ct) =>
        (await GetByIdOrThrowAsync(id, ct)).ToDto();

    public async Task<VendorDto> CreateAsync(CreateVendorRequest request, CancellationToken ct)
    {
        var code = request.VendorCode.Trim().ToUpperInvariant();
        EnsurePhoneIsValid(request.Phone);
        if (await vendors.CodeExistsAsync(code, ct))
            throw new ConflictException($"Vendor code '{code}' already exists.");

        var vendor = new Vendor { VendorCode = code, IsActive = true };
        vendor.Apply(request);

        vendors.Add(vendor);
        await vendors.SaveChangesAsync(ct);
        return vendor.ToDto();
    }

    public async Task<VendorDto> UpdateAsync(int id, UpdateVendorRequest request, CancellationToken ct)
    {
        var vendor = await GetByIdOrThrowAsync(id, ct);
        EnsurePhoneIsValid(request.Phone);
        vendor.Apply(request);
        await vendors.SaveChangesAsync(ct);
        return vendor.ToDto();
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken ct)
    {
        var vendor = await GetByIdOrThrowAsync(id, ct);
        if (vendor.IsActive == isActive) return;
        vendor.IsActive = isActive;
        await vendors.SaveChangesAsync(ct);
    }

    private static readonly Regex PhonePattern = new(@"^[6-9]\d{9}$");

    private static void EnsurePhoneIsValid(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return;

        if (!PhonePattern.IsMatch(phone.Trim()))
            throw new BusinessRuleException(
                "Phone number must be exactly 10 digits and start with 6, 7, 8 or 9.");
    }
    private async Task<Vendor> GetByIdOrThrowAsync(int id, CancellationToken ct) =>
        await vendors.GetByIdAsync(id, ct) ?? throw new NotFoundException("Vendor not found.");
}