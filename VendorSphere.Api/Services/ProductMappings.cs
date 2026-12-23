using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Services;

public static class ProductMappings
{
    public static ProductListItemDto ToListItem(this Product p)
    {
        var active = p.VendorProducts.Where(o => o.IsActive).ToList();
        return new(p.Id, p.Name, p.Category, p.IsActive, active.Count,
            active.Count == 0 ? null : active.Min(o => o.Price));
    }

    public static ProductDto ToDto(this Product p) =>
        new(p.Id, p.Name, p.Description, p.Category, p.IsActive,
            p.VendorProducts.Where(o => o.IsActive).OrderBy(o => o.Price).Select(o => o.ToDto()).ToList());

    public static OfferDto ToDto(this VendorProduct o) =>
        new(o.VendorId, o.Vendor.VendorCode, o.Vendor.Name, o.Vendor.IsActive, o.Price, o.LeadTimeDays);

    public static void Apply(this Product p, ProductRequest r)
    {
        p.Name = r.Name.Trim();
        p.Description = r.Description?.Trim();
        p.Category = r.Category.Trim();
    }
}