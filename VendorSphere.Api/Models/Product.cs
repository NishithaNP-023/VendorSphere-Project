using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class Product
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string Category { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual Organization Organization { get; set; } = null!;

    public virtual ICollection<Poline> Polines { get; set; } = new List<Poline>();

    public virtual ICollection<VendorProduct> VendorProducts { get; set; } = new List<VendorProduct>();
}
