namespace ARMS.Core;

/// <summary>The interview verdict for one application.</summary>
public sealed record InterviewSummary(double? Average, int Interviews, bool OfferEligible, string Reason);

/// <summary>
/// Turns interview scores into an offer decision. The bar is deliberately plain: two interviews,
/// an average of 3.5 or better, and no single score below 2.
/// </summary>
public sealed class ScoringService
{
    public const int MinimumInterviews = 2;
    public const double MinimumAverage = 3.5;
    public const int MinimumSingleScore = 2;

    public InterviewSummary Summarise(IEnumerable<Interview> interviews)
    {
        var list = interviews.ToList();

        if (list.Count == 0)
            return new InterviewSummary(null, 0, false, "No interviews recorded yet.");

        var average = Math.Round(list.Average(i => i.Score), 2);

        if (list.Any(i => i.Score < MinimumSingleScore))
            return new InterviewSummary(average, list.Count, false,
                $"A score below {MinimumSingleScore} rules out an offer.");

        if (list.Count < MinimumInterviews)
            return new InterviewSummary(average, list.Count, false,
                $"Only {list.Count} interview; {MinimumInterviews} are needed before an offer.");

        if (average < MinimumAverage)
            return new InterviewSummary(average, list.Count, false,
                $"Average {average:0.00} is below the {MinimumAverage:0.0} bar.");

        return new InterviewSummary(average, list.Count, true,
            $"Average {average:0.00} from {list.Count} interviews.");
    }
}
