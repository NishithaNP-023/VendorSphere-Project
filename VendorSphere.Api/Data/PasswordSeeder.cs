using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Data;

public static class PasswordSeeder
{
    public static async Task SeedPendingPasswordsAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VendorSphereDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var pending = await db.Users.IgnoreQueryFilters().Where(u => u.PasswordHash == "PENDING").ToListAsync();
        foreach (var user in pending)
            user.PasswordHash = hasher.HashPassword(user, "Password@123");

        if (pending.Count > 0) await db.SaveChangesAsync();
    }
}