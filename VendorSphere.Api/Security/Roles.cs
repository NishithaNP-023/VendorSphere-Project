namespace VendorSphere.Api.Security;

public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string OrgAdmin = "OrgAdmin";
    public const string Officer = "Officer";
    public const string AdminOrOfficer = OrgAdmin + "," + Officer;
}