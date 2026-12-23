namespace VendorSphere.Api.Domain.Recommendation;

public record Candidate(int VendorId, decimal UnitPrice, int LeadTimeDays, bool MeetsDeadline, decimal? Score)
{
    public decimal ScoreForRanking => Score ?? -1m;
}

public interface IRankingStrategy
{
    string Name { get; }
    string Description { get; }
    IEnumerable<Candidate> Sort(IEnumerable<Candidate> candidates);
}

public abstract class DeadlineFirstRanking : IRankingStrategy
{
    public abstract string Name { get; }
    public abstract string Description { get; }

    public IEnumerable<Candidate> Sort(IEnumerable<Candidate> candidates)
    {
        var meetsDeadlineFirst = candidates.OrderByDescending(candidate => candidate.MeetsDeadline);
        return ApplyTieBreakers(meetsDeadlineFirst).ThenBy(candidate => candidate.VendorId);
    }

    protected abstract IOrderedEnumerable<Candidate> ApplyTieBreakers(
        IOrderedEnumerable<Candidate> candidates);
}

public class BalancedRanking : DeadlineFirstRanking
{
    public override string Name => RankingPriority.Balanced;

    public override string Description =>
        "Vendors that meet the deadline come first, then the best score, then the lowest price.";

    protected override IOrderedEnumerable<Candidate> ApplyTieBreakers(
        IOrderedEnumerable<Candidate> candidates) =>
        candidates.ThenByDescending(candidate => candidate.ScoreForRanking)
                  .ThenBy(candidate => candidate.UnitPrice);
}

public class UrgentRanking : DeadlineFirstRanking
{
    public override string Name => RankingPriority.Urgent;

    public override string Description =>
        "Vendors that meet the deadline come first, then the fastest delivery, then the best score.";

    protected override IOrderedEnumerable<Candidate> ApplyTieBreakers(
        IOrderedEnumerable<Candidate> candidates) =>
        candidates.ThenBy(candidate => candidate.LeadTimeDays)
                  .ThenByDescending(candidate => candidate.ScoreForRanking);
}

public class LowestCostRanking : DeadlineFirstRanking
{
    public override string Name => RankingPriority.LowestCost;

    public override string Description =>
        "Vendors that meet the deadline come first, then the lowest price, then the best score.";

    protected override IOrderedEnumerable<Candidate> ApplyTieBreakers(
        IOrderedEnumerable<Candidate> candidates) =>
        candidates.ThenBy(candidate => candidate.UnitPrice)
                  .ThenByDescending(candidate => candidate.ScoreForRanking);
}