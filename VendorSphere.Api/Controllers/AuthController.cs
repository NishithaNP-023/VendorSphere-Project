using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth, ICurrentUser currentUser) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(await auth.LoginAsync(request, ct));

    [Authorize, HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        id = currentUser.UserId,
        username = User.Identity!.Name,
        role = currentUser.Role,
        organizationId = currentUser.OrganizationId
    });
}