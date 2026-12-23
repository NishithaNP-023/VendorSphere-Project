using Moq;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Services;

namespace VendorSphere.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<IVendorRepository> _vendors = new();
    private readonly ProductService _sut;

    public ProductServiceTests() => _sut = new ProductService(_products.Object, _vendors.Object);

    private static Vendor V(int id, bool active = true) =>
        new() { Id = id, VendorCode = $"V{id}", Name = $"Vendor {id}", IsActive = active };

    private static ProductRequest Request(params (int vendorId, decimal price)[] offers) => new()
    {
        Name = "Pump",
        Category = "Component",
        Offers = offers.Select(o => new OfferRequest { VendorId = o.vendorId, Price = o.price, LeadTimeDays = 5 }).ToList()
    };

    private void VendorsExist(params Vendor[] vendors) =>
        _vendors.Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(vendors.ToList());

    [Fact]
    public async Task Create_LinksVendors_CheapestFirst_AndSaves()
    {
        VendorsExist(V(1), V(2));

        var dto = await _sut.CreateAsync(Request((1, 100m), (2, 90m)), CancellationToken.None);

        Assert.Equal(2, dto.Offers.Count);
        Assert.Equal(90m, dto.Offers[0].Price);
        _products.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_SameVendorTwice_ThrowsBusinessRule()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.CreateAsync(Request((1, 100m), (1, 90m)), CancellationToken.None));
    }

    [Fact]
    public async Task Create_UnknownVendor_ThrowsNotFound()
    {
        VendorsExist(V(1));   // vendor 2 does not exist in this organization

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.CreateAsync(Request((1, 100m), (2, 90m)), CancellationToken.None));
    }

    [Fact]
    public async Task Create_InactiveVendor_ThrowsBusinessRule()
    {
        VendorsExist(V(1, active: false));

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.CreateAsync(Request((1, 100m)), CancellationToken.None));
    }

    [Fact]
    public async Task Update_RemovedVendor_IsSwitchedOff_NotDeleted()
    {
        var v1 = V(1);
        var v2 = V(2);
        var product = new Product
        {
            Id = 5,
            Name = "Pump",
            VendorProducts = new List<VendorProduct>
            {
                new() { VendorId = 1, Vendor = v1, Price = 100, IsActive = true },
                new() { VendorId = 2, Vendor = v2, Price = 90, IsActive = true }
            }
        };
        _products.Setup(r => r.GetByIdWithOffersAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        VendorsExist(v1);

        var dto = await _sut.UpdateAsync(5, Request((1, 110m)), CancellationToken.None);

        Assert.Single(dto.Offers);
        Assert.Equal(110m, dto.Offers[0].Price);
        Assert.False(product.VendorProducts.Single(o => o.VendorId == 2).IsActive);
    }
}