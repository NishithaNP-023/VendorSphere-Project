using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class VendorProduct
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public int VendorId { get; set; }

    public int ProductId { get; set; }

    public decimal Price { get; set; }

    public int LeadTimeDays { get; set; }

    public bool IsActive { get; set; }

    public virtual Organization Organization { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Vendor Vendor { get; set; } = null!;
}
