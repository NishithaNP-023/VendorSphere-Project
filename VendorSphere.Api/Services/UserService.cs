using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;

namespace VendorSphere.Api.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct);
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct);
    Task SetActiveAsync(int id, bool isActive, CancellationToken ct);
    Task ResetPasswordAsync(int id, string newPassword, CancellationToken ct);
}

public class UserService(IUserRepository users, IPasswordService passwords, ICurrentUser currentUser) : IUserService
{
    private static readonly string[] AllowedRoles = [Roles.OrgAdmin, Roles.Officer];

    public async Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct) =>
        (await users.GetAllAsync(ct)).Select(user => user.ToDto()).ToList();

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct)
    {
        if (!AllowedRoles.Contains(request.Role))
            throw new BusinessRuleException("Role must be OrgAdmin or Officer.");

        var username = request.Username.Trim();
        if (await users.UsernameExistsAsync(username, ct))
            throw new ConflictException($"Username '{username}' is already taken.");

        var user = new User { Username = username, Role = request.Role, IsActive = true, OrganizationId = currentUser.OrganizationId };
        user.PasswordHash = passwords.CreateHash(user, request.Password);

        users.Add(user);
        await users.SaveChangesAsync(ct);
        return user.ToDto();
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken ct)
    {
        var user = await GetByIdOrThrowAsync(id, ct);
        if (!isActive && user.Id == currentUser.UserId)
            throw new BusinessRuleException("You cannot deactivate your own account.");
        if (user.IsActive == isActive) return;

        user.IsActive = isActive;
        await users.SaveChangesAsync(ct);
    }

    public async Task ResetPasswordAsync(int id, string newPassword, CancellationToken ct)
    {
        var user = await GetByIdOrThrowAsync(id, ct);
        user.PasswordHash = passwords.CreateHash(user, newPassword);
        await users.SaveChangesAsync(ct);
    }

    private async Task<User> GetByIdOrThrowAsync(int id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new NotFoundException("User not found.");
}

public static class UserMappings
{
    public static UserDto ToDto(this User user) => new(user.Id, user.Username, user.Role, user.IsActive);
}