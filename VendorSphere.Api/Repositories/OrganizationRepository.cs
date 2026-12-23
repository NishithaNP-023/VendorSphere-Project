using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public interface IOrganizationRepository
{
    Task<List<Organization>> GetAllAsync(CancellationToken ct);
    Task<Organization?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, CancellationToken ct);
    Task AddWithAdminAsync(Organization org, OrganizationSetting settings, User admin, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public class OrganizationRepository(VendorSphereDbContext context) : RepositoryBase(context), IOrganizationRepository
{
    public Task<List<Organization>> GetAllAsync(CancellationToken ct) =>
        Db.Organizations.AsNoTracking().OrderBy(o => o.Name).ToListAsync(ct);

    public Task<Organization?> GetByIdAsync(int id, CancellationToken ct) =>
        Db.Organizations.FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<bool> NameExistsAsync(string name, CancellationToken ct) =>
        Db.Organizations.AnyAsync(o => o.Name == name, ct);

    public async Task AddWithAdminAsync(Organization org, OrganizationSetting settings, User admin, CancellationToken ct)
    {
        await using var transaction = await Db.Database.BeginTransactionAsync(ct);

        Db.Organizations.Add(org);
        await SaveChangesAsync(ct);

        settings.OrganizationId = org.Id;
        admin.OrganizationId = org.Id;
        Db.OrganizationSettings.Add(settings);
        Db.Users.Add(admin);
        await SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
    }
}