using VendorSphere.Api.Dtos;
using VendorSphere.Api.Models;

namespace VendorSphere.Api.Services;

public static class VendorMappings
{
    public static VendorDto ToDto(this Vendor v) =>
        new(v.Id, v.VendorCode, v.Name, v.Category, v.ContactPerson, v.Email, v.Phone, v.Address, v.IsActive);

    public static void Apply(this Vendor v, VendorDetailsRequest r)
    {
        v.Name = r.Name.Trim();
        v.Category = r.Category.Trim();
        v.ContactPerson = r.ContactPerson.Trim();
        v.Email = r.Email.Trim();
        v.Phone = r.Phone.Trim();
        v.Address = r.Address?.Trim();
    }
}