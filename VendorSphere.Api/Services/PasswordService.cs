using Microsoft.AspNetCore.Identity;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Security;

public interface IPasswordService
{
    string CreateHash(User user, string password);
    bool Matches(User user, string password);
}

public class PasswordService(IPasswordHasher<User> hasher) : IPasswordService
{
    public string CreateHash(User user, string password)
    {
        PasswordPolicy.EnsureValid(password);
        return hasher.HashPassword(user, password);
    }

    public bool Matches(User user, string password) =>
        hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}