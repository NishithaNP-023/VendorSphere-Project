using VendorSphere.Api.Domain.Recommendation;

namespace VendorSphere.Tests;

public class RankingStrategyTests
{
    // A: cheap-ish, slow, good score.  B: fast, expensive.  C: misses the deadline but cheapest, best score.  D: not rated.
    private static readonly Candidate A = new(1, 100m, 10, true, 90m);
    private static readonly Candidate B = new(2, 150m, 3, true, 80m);
    private static readonly Candidate C = new(3, 50m, 20, false, 95m);
    private static readonly Candidate D = new(4, 60m, 5, true, null);

    private static int[] Order(IRankingStrategy strategy) =>
        strategy.Sort([A, B, C, D]).Select(c => c.VendorId).ToArray();

    [Fact]
    public void Balanced_ScoreFirst_UnratedAfterRated_LateLast() =>
        Assert.Equal([1, 2, 4, 3], Order(new BalancedRanking()));

    [Fact]
    public void Urgent_FastestFirst_LateLast() =>
        Assert.Equal([2, 4, 1, 3], Order(new UrgentRanking()));

    [Fact]
    public void LowestCost_CheapestFirst_LateLast() =>
        Assert.Equal([4, 1, 2, 3], Order(new LowestCostRanking()));
}