using VendorSphere.Api.Exceptions;

namespace VendorSphere.Api.Security;

public static class PasswordPolicy
{
    public static void EnsureValid(string password)
    {
        if (password.Length < 8 || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            throw new BusinessRuleException("Password must be at least 8 characters and contain a letter and a digit.");
    }
}