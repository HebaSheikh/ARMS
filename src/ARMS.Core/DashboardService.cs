namespace ARMS.Core;

/// <summary>The numbers the agency looks at first thing in the morning.</summary>
public sealed record AgencySnapshot(
    int OpenJobs,
    int OpenPositions,
    int ActiveApplications,
    int HiresLast90Days,
    double? AverageTimeToFillDays,
    int CandidatesDueForAnonymisation);

public sealed class DashboardService
{
    private readonly TimeToFillService _timeToFill = new();
    private readonly RetentionService _retention = new();

    public AgencySnapshot Summarise(
        IEnumerable<Job> jobs,
        IEnumerable<Candidate> candidates,
        IEnumerable<Application> applications,
        DateOnly asOf)
    {
        var jobList = jobs.ToList();
        var candidateList = candidates.ToList();
        var applicationList = applications.ToList();

        return new AgencySnapshot(
            OpenJobs: jobList.Count(j => j.IsOpen),
            OpenPositions: jobList.Where(j => j.IsOpen).Sum(j => j.Openings),
            ActiveApplications: applicationList.Count(a => !PipelineRules.IsClosed(a.Stage)),
            HiresLast90Days: _timeToFill.HiresSince(applicationList, asOf, 90),
            AverageTimeToFillDays: _timeToFill.Average(_timeToFill.PerJob(jobList, applicationList)),
            CandidatesDueForAnonymisation: _retention.DueForAnonymisation(candidateList, asOf).Count);
    }

    public IReadOnlyDictionary<ApplicationStage, int> StageCounts(IEnumerable<Application> applications) =>
        Enum.GetValues<ApplicationStage>()
            .ToDictionary(stage => stage, stage => applications.Count(a => a.Stage == stage));
}
