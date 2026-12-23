using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Controllers;

[ApiController]
[Route("api/vendors")]
[Authorize(Roles = Roles.AdminOrOfficer)]
public class VendorsController(IVendorService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<VendorDto>>> Search([FromQuery] VendorQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, ct));

    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<string>>> Categories(CancellationToken ct) =>
        Ok(await service.GetCategoriesAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VendorDto>> Get(int id, CancellationToken ct) =>
        Ok(await service.GetAsync(id, ct));

    [HttpPost, Authorize(Roles = Roles.OrgAdmin)]
    public async Task<ActionResult<VendorDto>> Create(CreateVendorRequest request, CancellationToken ct)
    {
        var vendor = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = vendor.Id }, vendor);
    }

    [HttpPut("{id:int}"), Authorize(Roles = Roles.OrgAdmin)]
    public async Task<ActionResult<VendorDto>> Update(int id, UpdateVendorRequest request, CancellationToken ct) =>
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
}