using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Roles = Roles.AdminOrOfficer)]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> Search([FromQuery] ProductQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, ct));

    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<string>>> Categories(CancellationToken ct) =>
        Ok(await service.GetCategoriesAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> Get(int id, CancellationToken ct) =>
        Ok(await service.GetAsync(id, ct));

    [HttpPost, Authorize(Roles = Roles.OrgAdmin)]
    public async Task<ActionResult<ProductDto>> Create(ProductRequest request, CancellationToken ct)
    {
        var product = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}"), Authorize(Roles = Roles.OrgAdmin)]
    public async Task<ActionResult<ProductDto>> Update(int id, ProductRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    [HttpPatch("{id:int}/deactivate"), Authorize(Roles = Roles.OrgAdmin)]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        await service.SetActiveAsync(id, false, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/activate"), Authorize(Roles = Roles.OrgAdmin)]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        await service.SetActiveAsync(id, true, ct);
        return NoContent();
    }

    [HttpGet("by-vendor/{vendorId:int}")]
    public async Task<ActionResult<IReadOnlyList<VendorOfferDto>>> ByVendor(int vendorId, CancellationToken ct) =>
    Ok(await service.GetOffersByVendorAsync(vendorId, ct));
}