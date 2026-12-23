using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public interface ISettingsRepository
{
    Task<OrganizationSetting?> GetAsync(CancellationToken ct);
    void Add(OrganizationSetting setting);
    Task SaveChangesAsync(CancellationToken ct);
}

public class SettingsRepository(VendorSphereDbContext context) : RepositoryBase(context), ISettingsRepository
{
    public Task<OrganizationSetting?> GetAsync(CancellationToken ct) =>
        Db.OrganizationSettings.FirstOrDefaultAsync(ct);

    public void Add(OrganizationSetting setting) => Db.OrganizationSettings.Add(setting);
}