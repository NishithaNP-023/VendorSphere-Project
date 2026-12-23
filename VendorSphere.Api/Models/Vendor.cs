using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class Vendor
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public string VendorCode { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? ContactPerson { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();

    public virtual Organization Organization { get; set; } = null!;

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<VendorProduct> VendorProducts { get; set; } = new List<VendorProduct>();
}
