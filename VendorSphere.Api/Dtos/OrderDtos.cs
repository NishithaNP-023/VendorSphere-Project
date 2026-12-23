using System.ComponentModel.DataAnnotations;

namespace VendorSphere.Api.Dtos;

public record OrderLineDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice,
    decimal LineTotal, int Received, int Rejected, int Accepted, int Pending);

public record DeliveryDto(int Id, int LineId, string ProductName, DateOnly DeliveryDate,
    int ReceivedQty, int InspectedQty, int RejectedQty, int AcceptedQty);

public record OrderListItemDto(int Id, string PONumber, int VendorId, string VendorName, DateOnly OrderDate,
    DateOnly ExpectedDate, string Status, bool IsOverdue, decimal Total, int OrderedQty, int AcceptedQty);

public record OrderDto(int Id, string PONumber, int VendorId, string VendorName, DateOnly OrderDate,
    DateOnly ExpectedDate, string Status, bool IsOverdue, decimal Total,
    IReadOnlyList<OrderLineDto> Lines, IReadOnlyList<DeliveryDto> Deliveries);

public class OrderLineRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a product.")] public int ProductId { get; set; }
    [Range(1, 1_000_000, ErrorMessage = "Quantity must be between 1 and 1,000,000.")] public int Quantity { get; set; }
    [Range(typeof(decimal), "0.01", "99999999", ErrorMessage = "Unit price must be greater than zero.")]
    public decimal UnitPrice { get; set; }
}

public class CreateOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a vendor.")] public int VendorId { get; set; }
    public DateOnly ExpectedDate { get; set; }
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    public List<OrderLineRequest> Lines { get; set; } = [];
}

public class OrderQuery : PagedQuery
{
    public string? Search { get; set; }       // PO number or vendor name
    public string? Status { get; set; }
    public int? VendorId { get; set; }
    public bool? Overdue { get; set; }
}