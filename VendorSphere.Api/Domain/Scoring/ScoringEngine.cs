namespace VendorSphere.Api.Domain.Scoring;

public class ScoringEngine(IEnumerable<IScoreCalculator> calculators)
{
    public ScoreResult Evaluate(ScoringInput input, Weights weights, int minCompletedOrders)
    {
        if (weights.Total <= 0)
            throw new ArgumentException("Weights must add up to more than zero.");

        if (input.CompletedOrders < minCompletedOrders)
            return ScoreResult.NotRated(input.CompletedOrders,
                $"Needs at least {minCompletedOrders} completed orders (has {input.CompletedOrders}).");

        var components = new List<ScoreComponent>();
        foreach (var calculator in calculators)
        {
            var component = calculator.Calculate(input);
            if (component is null)
                return ScoreResult.NotRated(input.CompletedOrders,
                    $"Not enough data to score {calculator.Key.ToLower()}.");
            components.Add(component);
        }

        var overall = Math.Round(components.Sum(c => c.Score * weights.For(c.Key)) / weights.Total, 2);
        return new ScoreResult(overall, VendorClass.ForScore(overall), input.CompletedOrders, components, null);
    }
}