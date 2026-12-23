using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Models;
using VendorSphere.Api.Security;

namespace VendorSphere.Api.Data;

public partial class VendorSphereDbContext
{
    private readonly ICurrentUser? _currentUser;

    public VendorSphereDbContext(DbContextOptions<VendorSphereDbContext> options, ICurrentUser currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    // -1 matches nothing, so with no organization the filter returns no rows (safe by default)
    private int CurrentOrgId => _currentUser?.OrganizationId ?? -1;
    private bool IsSuperAdmin => _currentUser?.IsSuperAdmin ?? false;

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vendor>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);
        modelBuilder.Entity<Product>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);
        modelBuilder.Entity<VendorProduct>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);
        modelBuilder.Entity<PurchaseOrder>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);
        modelBuilder.Entity<Poline>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);
        modelBuilder.Entity<Delivery>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);
        modelBuilder.Entity<Evaluation>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);
        modelBuilder.Entity<OrganizationSetting>().HasQueryFilter(e => e.OrganizationId == CurrentOrgId);

        // The Super Admin manages organizations and their admins, but sees no business data
        modelBuilder.Entity<Organization>().HasQueryFilter(e => IsSuperAdmin || e.Id == CurrentOrgId);
        modelBuilder.Entity<User>().HasQueryFilter(e => IsSuperAdmin || e.OrganizationId == CurrentOrgId);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyTenant();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        ApplyTenant();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
    }

    // New rows get the user's organization automatically; writing to another organization is blocked
    private void ApplyTenant()
    {
        if (_currentUser?.OrganizationId is not int orgId) return;

        foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.OrganizationId == 0)
                    entry.Entity.OrganizationId = orgId;
                else if (entry.Entity.OrganizationId != orgId)
                    throw new InvalidOperationException("Cross-organization write blocked.");
            }
            else if (entry.State == EntityState.Modified &&
                     entry.Property(nameof(ITenantEntity.OrganizationId)).IsModified)
            {
                throw new InvalidOperationException("OrganizationId cannot be changed.");
            }
        }
    }
}