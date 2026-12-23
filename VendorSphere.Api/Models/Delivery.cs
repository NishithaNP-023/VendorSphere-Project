using System;
using System.Collections.Generic;

namespace VendorSphere.Api.Models;

public partial class Delivery
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public int PolineId { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public int ReceivedQty { get; set; }

    public int InspectedQty { get; set; }

    public int RejectedQty { get; set; }

    public int RecordedByUserId { get; set; }

    public virtual Organization Organization { get; set; } = null!;

    public virtual Poline Poline { get; set; } = null!;

    public virtual User RecordedByUser { get; set; } = null!;
}
