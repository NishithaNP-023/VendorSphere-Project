namespace VendorSphere.Api.Domain.Scoring;

public interface IScoreCalculator
{
    string Key { get; }
    ScoreComponent? Calculate(ScoringInput input);   // null means "not enough data"
}

public abstract class ScoreCalculator : IScoreCalculator
{
    public abstract string Key { get; }
    public abstract ScoreComponent? Calculate(ScoringInput input);

    protected ScoreComponent Result(decimal score, string detail) =>
        new(Key, Math.Round(score, 2), detail);
}

public class DeliveryScoreCalculator : ScoreCalculator
{
    public override string Key => Criteria.Delivery;

    public override ScoreComponent? Calculate(ScoringInput input)
    {
        var total = input.Deliveries.Count;
        if (total == 0) return null;

        var onTime = input.Deliveries.Count(d => d.DeliveryDate <= d.ExpectedDate);
        return Result(100m * onTime / total, $"{onTime} of {total} deliveries arrived on or before the expected date.");
    }
}

public class QualityScoreCalculator : ScoreCalculator
{
    public override string Key => Criteria.Quality;

    public override ScoreComponent? Calculate(ScoringInput input)
    {
        var inspected = input.Deliveries.Sum(d => d.InspectedQty);
        if (inspected == 0) return null;

        var rejected = input.Deliveries.Sum(d => d.RejectedQty);
        return Result(100m * (inspected - rejected) / inspected, $"{rejected} of {inspected} inspected items were rejected.");
    }
}

public class PricingScoreCalculator : ScoreCalculator
{
    public override string Key => Criteria.Pricing;

    public override ScoreComponent? Calculate(ScoringInput input)
    {
        if (input.Prices.Count == 0) return null;

        var average = input.Prices.Average(p => 100m * p.LowestPrice / p.VendorPrice);
        return Result(average, $"Compared with the lowest price for each of its {input.Prices.Count} product(s).");
    }
}