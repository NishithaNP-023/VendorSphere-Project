namespace VendorSphere.Api.Models;

public interface ITenantEntity { int OrganizationId { get; set; } }

public partial class Vendor : ITenantEntity { }
public partial class Product : ITenantEntity { }
public partial class VendorProduct : ITenantEntity { }
public partial class PurchaseOrder : ITenantEntity { }
public partial class Poline : ITenantEntity { }
public partial class Delivery : ITenantEntity { }
public partial class Evaluation : ITenantEntity { }
public partial class OrganizationSetting : ITenantEntity { }