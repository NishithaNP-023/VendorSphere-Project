using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class Evaluation
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public int VendorId { get; set; }

    public decimal DeliveryScore { get; set; }

    public decimal QualityScore { get; set; }

    public decimal PricingScore { get; set; }

    public decimal OverallScore { get; set; }

    public string Class { get; set; } = null!;

    public int CompletedOrders { get; set; }

    public DateTime EvaluatedAt { get; set; }

    public virtual Organization Organization { get; set; } = null!;

    public virtual Vendor Vendor { get; set; } = null!;
}
