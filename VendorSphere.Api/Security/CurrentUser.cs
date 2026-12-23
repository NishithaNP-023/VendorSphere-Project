using System.Security.Claims;

namespace VendorSphere.Api.Security;

public interface ICurrentUser
{
    int? UserId { get; }
    int? OrganizationId { get; }
    string? Role { get; }
    bool IsSuperAdmin { get; }
}

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;
    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    private ClaimsPrincipal? P => _accessor.HttpContext?.User;

    public int? UserId => int.TryParse(P?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    public int? OrganizationId => int.TryParse(P?.FindFirstValue("OrganizationId"), out var o) ? o : null;
    public string? Role => P?.FindFirstValue(ClaimTypes.Role);
    public bool IsSuperAdmin => Role == "SuperAdmin";
}