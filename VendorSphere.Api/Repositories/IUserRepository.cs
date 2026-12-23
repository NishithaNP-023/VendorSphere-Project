using VendorSphere.Api.Models;

namespace VendorSphere.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameForLoginAsync(string username, CancellationToken ct);
    Task<List<User>> GetAllAsync(CancellationToken ct);
    Task<User?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> UsernameExistsAsync(string username, CancellationToken ct);
    void Add(User user);
    Task SaveChangesAsync(CancellationToken ct);
}