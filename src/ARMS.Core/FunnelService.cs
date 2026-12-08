namespace ARMS.Core;

/// <summary>One step of the funnel: how many applications reached this stage, and the step conversion.</summary>
public sealed record FunnelStep(string Stage, int Reached, double? ConversionFromPrevious);

public sealed class FunnelService
{
    /// <summary>
    /// Counts applications that reached each stage on the main path. "Reached" means the
    /// application is at that stage or further along, so the numbers never go up down the funnel.
    /// Rejected and withdrawn applications count for the stages they had already reached.
    /// </summary>
    public IReadOnlyList<FunnelStep> Build(IEnumerable<Application> applications, string? jobId = null)
    {
        var list = applications.Where(a => jobId is null || a.JobId == jobId).ToList();
        var steps = new List<FunnelStep>();
        int? previous = null;

        foreach (var stage in PipelineRules.MainPath)
        {
            var index = PipelineRules.StageIndex(stage);
            var reached = list.Count(a => PipelineRules.ReachedIndex(a) >= index);
            double? conversion = previous is null || previous == 0
                ? null
                : Math.Round((double)reached / previous.Value, 3);

            steps.Add(new FunnelStep(stage.ToString(), reached, conversion));
            previous = reached;
        }

        return steps;
    }

    /// <summary>The step that loses the most people, ignoring the first step which has no conversion.</summary>
    public FunnelStep? WeakestStep(IEnumerable<Application> applications) =>
        Build(applications)
            .Where(s => s.ConversionFromPrevious is not null && s.Reached > 0)
            .OrderBy(s => s.ConversionFromPrevious)
            .FirstOrDefault();

    /// <summary>Applications sitting still for longer than the given number of days.</summary>
    public IReadOnlyList<Application> Stalled(IEnumerable<Application> applications, DateOnly asOf, int staleAfterDays = 14) =>
        applications
            .Where(a => !PipelineRules.IsClosed(a.Stage))
            .Where(a => PipelineRules.DaysInStage(a, asOf) > staleAfterDays)
            .OrderByDescending(a => PipelineRules.DaysInStage(a, asOf))
            .ToList();
}
