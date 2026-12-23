using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = Roles.AdminOrOfficer)]
public class DashboardController(IDashboardService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get(CancellationToken ct) => Ok(await service.GetAsync(ct));
}