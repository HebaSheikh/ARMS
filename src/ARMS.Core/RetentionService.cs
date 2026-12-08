namespace ARMS.Core;

/// <summary>A candidate that should be anonymised, and the rule that flagged it.</summary>
public sealed record RetentionFlag(Candidate Candidate, string Reason);

/// <summary>
/// The GDPR side of the pipeline: how long candidate data may be kept, when it has to go, and
/// what "gone" means. Anonymising strips the name and email but keeps the record, so the funnel
/// and time-to-fill numbers do not change when someone is forgotten.
/// </summary>
public sealed class RetentionService
{
    /// <summary>Twenty-four months of silence is the end of the retention window.</summary>
    public const int RetentionDays = 730;

    /// <summary>Someone who never gave consent gets 30 days before the record is removed.</summary>
    public const int NoConsentGraceDays = 30;

    public string? Reason(Candidate candidate, DateOnly asOf)
    {
        if (candidate.IsAnonymised) return null;

        var idle = Math.Max(0, asOf.DayNumber - candidate.LastActivityOn.DayNumber);

        if (!candidate.GdprConsent && idle >= NoConsentGraceDays)
            return $"No consent on file and idle {idle} days";

        if (idle >= RetentionDays)
            return $"Idle {idle} days, past the {RetentionDays}-day retention window";

        return null;
    }

    public IReadOnlyList<RetentionFlag> DueForAnonymisation(IEnumerable<Candidate> candidates, DateOnly asOf) =>
        candidates
            .Select(c => new RetentionFlag(c, Reason(c, asOf) ?? string.Empty))
            .Where(f => f.Reason.Length > 0)
            .OrderBy(f => f.Candidate.LastActivityOn)
            .ToList();

    /// <summary>Returns the candidate list with every due record anonymised. Idempotent.</summary>
    public IReadOnlyList<Candidate> Anonymise(IEnumerable<Candidate> candidates, DateOnly asOf) =>
        candidates.Select(c => Reason(c, asOf) is null ? c : c.Anonymise(asOf)).ToList();

    /// <summary>How many days until the retention window closes, for a candidate still inside it.</summary>
    public int? DaysUntilDue(Candidate candidate, DateOnly asOf)
    {
        if (candidate.IsAnonymised) return null;
        var idle = Math.Max(0, asOf.DayNumber - candidate.LastActivityOn.DayNumber);
        var limit = candidate.GdprConsent ? RetentionDays : NoConsentGraceDays;
        var remaining = limit - idle;
        return remaining <= 0 ? 0 : remaining;
    }
}
