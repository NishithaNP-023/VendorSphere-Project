using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;

namespace VendorSphere.Api.Services;

public class AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.GetByUsernameForLoginAsync(request.Username.Trim(), ct);

        if (user is null || !passwords.Matches(user, request.Password))
            throw new UnauthorizedException("Invalid username or password.");

        EnsureAccountAndOrganizationAreActive(user);

        return new LoginResponse(tokens.CreateToken(user), user.Username, user.Role, user.OrganizationId);
    }

    private static void EnsureAccountAndOrganizationAreActive(User user)
    {
        if (!user.IsActive)
            throw new UnauthorizedException("This account is inactive.");

        var belongsToOrganization = user.OrganizationId != null;
        if (belongsToOrganization && user.Organization?.IsActive != true)
            throw new UnauthorizedException("This organization is inactive.");
    }
}