using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public class RecordDeliveryRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose an item.")]
    public int LineId { get; set; }

    public DateOnly DeliveryDate { get; set; }

    [Range(1, 1_000_000, ErrorMessage = "Received quantity must be at least 1.")]
    public int ReceivedQty { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Inspected quantity cannot be negative.")]
    public int InspectedQty { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Rejected quantity cannot be negative.")]
    public int RejectedQty { get; set; }
}