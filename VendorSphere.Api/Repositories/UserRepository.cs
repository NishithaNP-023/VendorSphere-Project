using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Data;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public class UserRepository(VendorSphereDbContext context) : RepositoryBase(context), IUserRepository
{
    public Task<User?> GetByUsernameForLoginAsync(string username, CancellationToken ct) =>
        Db.Users.IgnoreQueryFilters()
            .Include(u => u.Organization)
            .FirstOrDefaultAsync(u => u.Username == username, ct);

    public Task<List<User>> GetAllAsync(CancellationToken ct) =>
        Db.Users.AsNoTracking().OrderBy(u => u.Username).ToListAsync(ct);

    public Task<User?> GetByIdAsync(int id, CancellationToken ct) =>
        Db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct) =>
        Db.Users.IgnoreQueryFilters().AnyAsync(u => u.Username == username, ct);

    public void Add(User user) => Db.Users.Add(user);
}