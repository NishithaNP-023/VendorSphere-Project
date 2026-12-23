using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;

namespace VendorSphere.Api.Services;

public class ProductService(IProductRepository products, IVendorRepository vendors) : IProductService
{
    public async Task<PagedResult<ProductListItemDto>> SearchAsync(ProductQuery query, CancellationToken ct)
    {
        var (items, total) = await products.SearchAsync(query, ct);
        return new PagedResult<ProductListItemDto>(
            items.Select(product => product.ToListItem()).ToList(), total, query.Page, query.PageSize);
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct) =>
        await products.GetCategoriesAsync(ct);

    public async Task<ProductDto> GetAsync(int id, CancellationToken ct) =>
        (await GetByIdOrThrowAsync(id, ct)).ToDto();

    public async Task<ProductDto> CreateAsync(ProductRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (await products.NameExistsAsync(name, null, ct))
            throw new ConflictException($"Product '{name}' already exists.");

        var product = new Product { IsActive = true };
        product.Apply(request);
        await SyncOffersAsync(product, request.Offers, ct);

        products.Add(product);
        await products.SaveChangesAsync(ct);
        return product.ToDto();
    }

    public async Task<ProductDto> UpdateAsync(int id, ProductRequest request, CancellationToken ct)
    {
        var product = await GetByIdOrThrowAsync(id, ct);

        var name = request.Name.Trim();
        if (await products.NameExistsAsync(name, id, ct))
            throw new ConflictException($"Product '{name}' already exists.");

        product.Apply(request);
        await SyncOffersAsync(product, request.Offers, ct);

        await products.SaveChangesAsync(ct);
        return product.ToDto();
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken ct)
    {
        var product = await GetByIdOrThrowAsync(id, ct);
        if (product.IsActive == isActive) return;
        product.IsActive = isActive;
        await products.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<VendorOfferDto>> GetOffersByVendorAsync(int vendorId, CancellationToken ct)
    {
        var offers = await products.GetActiveOffersAsync(vendorId, null, ct);
        return offers.Select(o => new VendorOfferDto(
            o.ProductId, o.Product.Name, o.Product.Category, o.Price, o.LeadTimeDays)).ToList();
    }

    private async Task SyncOffersAsync(Product product, IReadOnlyList<OfferRequest> requested, CancellationToken ct)
    {
        var vendorIds = requested.Select(offer => offer.VendorId).ToList();

        ValidateUniqueVendorIds(vendorIds);

        var foundVendors = await GetRequestedVendorsAsync(vendorIds, ct);

        ValidateAllVendorsFound(foundVendors, vendorIds);

        DeactivateRemovedOffers(product, vendorIds);

        SyncRequestedOffers(product, requested, foundVendors);
    }

    private static void ValidateUniqueVendorIds(List<int> vendorIds)
    {
        if (vendorIds.Distinct().Count() != vendorIds.Count)
            throw new BusinessRuleException("A vendor can be listed only once per product.");
    }

    private async Task<Dictionary<int, Vendor>> GetRequestedVendorsAsync(List<int> vendorIds, CancellationToken ct)
    {
        return (await vendors.GetByIdsAsync(vendorIds, ct))
            .ToDictionary(vendor => vendor.Id);
    }

    private static void ValidateAllVendorsFound(Dictionary<int, Vendor> foundVendors, List<int> vendorIds)
    {
        if (foundVendors.Count != vendorIds.Count)
            throw new NotFoundException("One or more selected vendors were not found.");
    }

    private static void DeactivateRemovedOffers(Product product, List<int> vendorIds)
    {
        foreach (var removed in product.VendorProducts.Where(offer => !vendorIds.Contains(offer.VendorId)))
            removed.IsActive = false;
    }

    private static void SyncRequestedOffers(Product product, IReadOnlyList<OfferRequest> requested, Dictionary<int, Vendor> foundVendors)
    {
        foreach (var request in requested)
        {
            var vendor = foundVendors[request.VendorId];
            var offer = product.VendorProducts.FirstOrDefault(
                existingOffer => existingOffer.VendorId == request.VendorId);

            if (!vendor.IsActive && offer?.IsActive != true)
                throw new BusinessRuleException($"Vendor '{vendor.Name}' is inactive and cannot be linked.");

            if (offer is null)
            {
                product.VendorProducts.Add(new VendorProduct
                {
                    VendorId = vendor.Id,
                    Vendor = vendor,
                    Price = request.Price,
                    LeadTimeDays = request.LeadTimeDays,
                    IsActive = true
                });
            }
            else
            {
                offer.Price = request.Price;
                offer.LeadTimeDays = request.LeadTimeDays;
                offer.IsActive = true;
            }
        }
    }

    private async Task<Product> GetByIdOrThrowAsync(int id, CancellationToken ct) =>
        await products.GetByIdWithOffersAsync(id, ct) ?? throw new NotFoundException("Product not found.");

    
}