namespace VendorSphere.Api.Domain.Scoring;

public static class Criteria
{
    public const string Delivery = "Delivery";
    public const string Quality = "Quality";
    public const string Pricing = "Pricing";
}

public static class VendorClass
{
    public const string Excellent = "Excellent";
    public const string Good = "Good";
    public const string Average = "Average";
    public const string NeedsImprovement = "Needs Improvement";
    public const string NotYetRated = "Not Yet Rated";

    public static string ForScore(decimal score) => score switch
    {
        >= 90 => Excellent,
        >= 75 => Good,
        >= 60 => Average,
        _ => NeedsImprovement
    };
}

public record DeliveryFact(DateOnly DeliveryDate, DateOnly ExpectedDate, int InspectedQty, int RejectedQty);
public record PriceFact(decimal VendorPrice, decimal LowestPrice);
public record ScoringInput(int CompletedOrders, IReadOnlyList<DeliveryFact> Deliveries, IReadOnlyList<PriceFact> Prices);

public record ScoreComponent(string Key, decimal Score, string Detail);

public record Weights(int Delivery, int Quality, int Pricing)
{
    public int Total => Delivery + Quality + Pricing;

    public int For(string key) => key switch
    {
        Criteria.Delivery => Delivery,
        Criteria.Quality => Quality,
        Criteria.Pricing => Pricing,
        _ => throw new ArgumentException($"Unknown criterion '{key}'.")
    };
}

public record ScoreResult(decimal? Overall, string Class, int CompletedOrders,
    IReadOnlyList<ScoreComponent> Components, string? Reason)
{
    public bool IsRated => Overall is not null;
    public decimal ScoreOf(string key) => Components.First(c => c.Key == key).Score;

    public static ScoreResult NotRated(int completedOrders, string reason) =>
        new(null, VendorClass.NotYetRated, completedOrders, [], reason);
}