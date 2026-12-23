using VendorSphere.Api.Domain.Scoring;

namespace VendorSphere.Tests;

public class ScoringEngineTests
{
    private static readonly DateOnly Expected = new(2026, 12, 1);
    private static readonly Weights Default = new(40, 40, 20);

    private readonly ScoringEngine _engine = new(
        [new DeliveryScoreCalculator(), new QualityScoreCalculator(), new PricingScoreCalculator()]);

    // 10 deliveries (8 on time, 2 late), 100 items inspected, 5 rejected, vendor price 100 vs lowest 80
    private static ScoringInput Sample(int completedOrders = 3)
    {
        var onTime = Enumerable.Range(0, 8).Select(_ => new DeliveryFact(Expected, Expected, 10, 0));
        var late = new[]
        {
            new DeliveryFact(Expected.AddDays(2), Expected, 10, 3),
            new DeliveryFact(Expected.AddDays(5), Expected, 10, 2)
        };
        return new ScoringInput(completedOrders, onTime.Concat(late).ToList(), [new PriceFact(100m, 80m)]);
    }

    [Fact]
    public void Rated_CombinesThreeScores_WithWeights()
    {
        var result = _engine.Evaluate(Sample(), Default, 3);

        Assert.Equal(80m, result.ScoreOf(Criteria.Delivery));
        Assert.Equal(95m, result.ScoreOf(Criteria.Quality));
        Assert.Equal(80m, result.ScoreOf(Criteria.Pricing));
        Assert.Equal(86m, result.Overall);          // (80*40 + 95*40 + 80*20) / 100
        Assert.Equal(VendorClass.Good, result.Class);
    }

    [Fact]
    public void DifferentWeights_GiveADifferentScore()
    {
        var result = _engine.Evaluate(Sample(), new Weights(50, 30, 20), 3);

        Assert.Equal(84.5m, result.Overall);
    }

    [Fact]
    public void TooFewCompletedOrders_IsNotYetRated()
    {
        var result = _engine.Evaluate(Sample(completedOrders: 2), Default, 3);

        Assert.False(result.IsRated);
        Assert.Equal(VendorClass.NotYetRated, result.Class);
        Assert.Contains("at least 3", result.Reason);
    }

    [Fact]
    public void NoInspectionData_IsNotYetRated()
    {
        var input = new ScoringInput(3, [new DeliveryFact(Expected, Expected, 0, 0)], [new PriceFact(10m, 10m)]);

        Assert.False(_engine.Evaluate(input, Default, 3).IsRated);
    }

    [Fact]
    public void NoPrices_IsNotYetRated()
    {
        var input = new ScoringInput(3, [new DeliveryFact(Expected, Expected, 10, 0)], []);

        Assert.False(_engine.Evaluate(input, Default, 3).IsRated);
    }

    [Theory]
    [InlineData(100, "Excellent")]
    [InlineData(90, "Excellent")]
    [InlineData(89.99, "Good")]
    [InlineData(75, "Good")]
    [InlineData(74.99, "Average")]
    [InlineData(60, "Average")]
    [InlineData(59.99, "Needs Improvement")]
    [InlineData(0, "Needs Improvement")]
    public void Classification_FollowsTheBoundaries(double score, string expected) =>
        Assert.Equal(expected, VendorClass.ForScore((decimal)score));
}