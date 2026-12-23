using VendorSphere.Api.Models;

namespace VendorSphere.Api.Security;

public interface ITokenService
{
    string CreateToken(User user);
}