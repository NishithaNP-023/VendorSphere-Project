using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Exceptions;

namespace VendorSphere.Api.Repositories;

public abstract class RepositoryBase(VendorSphereDbContext context)
{
    protected VendorSphereDbContext Db { get; } = context;

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await Db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new ConflictException("A record with the same unique value already exists.");
        }
    }
}