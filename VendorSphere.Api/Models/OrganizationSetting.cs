using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class OrganizationSetting
{
    public int OrganizationId { get; set; }

    public int DeliveryWeight { get; set; }

    public int QualityWeight { get; set; }

    public int PricingWeight { get; set; }

    public int MinCompletedOrders { get; set; }

    public virtual Organization Organization { get; set; } = null!;
}
