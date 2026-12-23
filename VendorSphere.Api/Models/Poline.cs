using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class Poline
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public int PurchaseOrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    public virtual Organization Organization { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;
}
