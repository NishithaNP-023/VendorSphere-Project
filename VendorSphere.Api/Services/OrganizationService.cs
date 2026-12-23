using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;

namespace VendorSphere.Api.Services;

public interface IOrganizationService
{
    Task<IReadOnlyList<OrganizationDto>> ListAsync(CancellationToken ct);
    Task<OrganizationDto> CreateAsync(CreateOrganizationRequest request, CancellationToken ct);
    Task SetActiveAsync(int id, bool isActive, CancellationToken ct);
}

public class OrganizationService(IOrganizationRepository orgs, IUserRepository users, IPasswordService passwords): IOrganizationService
{
    public async Task<IReadOnlyList<OrganizationDto>> ListAsync(CancellationToken ct) =>
        (await orgs.GetAllAsync(ct)).Select(o => o.ToDto()).ToList();

    public async Task<OrganizationDto> CreateAsync(CreateOrganizationRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var username = request.AdminUsername.Trim();

        if (await orgs.NameExistsAsync(name, ct))
            throw new ConflictException($"Organization '{name}' already exists.");
        if (await users.UsernameExistsAsync(username, ct))
            throw new ConflictException($"Username '{username}' is already taken.");
        

        var org = new Organization { Name = name, IsActive = true, CreatedAt = DateTime.Now };
        var admin = new User { Username = username, Role = Roles.OrgAdmin, IsActive = true };
        admin.PasswordHash = passwords.CreateHash(admin, request.AdminPassword);
        var settings = new OrganizationSetting
        {
            DeliveryWeight = 40,
            QualityWeight = 40,
            PricingWeight = 20,
            MinCompletedOrders = 3
        };

        await orgs.AddWithAdminAsync(org, settings, admin, ct);
        return org.ToDto();
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken ct)
    {
        var org = await orgs.GetByIdAsync(id, ct) ?? throw new NotFoundException("Organization not found.");
        if (org.IsActive == isActive) return;

        org.IsActive = isActive;
        await orgs.SaveChangesAsync(ct);
    }
}

public static class OrganizationMappings
{
    public static OrganizationDto ToDto(this Organization o) => new(o.Id, o.Name, o.IsActive, o.CreatedAt);
}