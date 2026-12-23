namespace VendorSphere.Api.Dtos;

public record DashboardDto(
    int TotalVendors, int ActiveVendors, int InactiveVendors,
    int TotalOrders, int PendingOrders, int PartiallyDeliveredOrders, int CompletedOrders, int CancelledOrders,
    int OverdueOrders, decimal ProcurementValue,
    IReadOnlyList<OrderListItemDto> RecentOrders, IReadOnlyList<OrderListItemDto> OverdueList);