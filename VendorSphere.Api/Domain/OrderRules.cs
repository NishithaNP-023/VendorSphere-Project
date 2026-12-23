namespace VendorSphere.Api.Domain;

public static class OrderStatus
{
    public const string Pending = "Pending";
    public const string PartiallyDelivered = "PartiallyDelivered";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
}

public static class RankingPriority
{
    public const string Balanced = "Balanced";
    public const string Urgent = "Urgent";
    public const string LowestCost = "LowestCost";
}

public static class OrderRules
{
    public static bool IsOpen(string status) =>
        status is OrderStatus.Pending or OrderStatus.PartiallyDelivered;

    public static bool IsOverdue(string status, DateOnly expectedDate, DateOnly today) =>
        IsOpen(status) && expectedDate < today;
}