using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class PurchaseOrder
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public string Ponumber { get; set; } = null!;

    public int VendorId { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly ExpectedDate { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User CreatedByUser { get; set; } = null!;

    public virtual Organization Organization { get; set; } = null!;

    public virtual ICollection<Poline> Polines { get; set; } = new List<Poline>();

    public virtual Vendor Vendor { get; set; } = null!;
}
