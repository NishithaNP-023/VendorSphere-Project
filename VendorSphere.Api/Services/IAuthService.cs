using VendorSphere.Api.Dtos;

namespace VendorSphere.Api.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct);
}