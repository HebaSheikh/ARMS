namespace ARMS.Core;

/// <summary>Days from a job opening to its first hire.</summary>
public sealed record TimeToFill(string JobId, string Title, string Department, int Days);

public sealed class TimeToFillService
{
    public IReadOnlyList<TimeToFill> PerJob(IEnumerable<Job> jobs, IEnumerable<Application> applications)
    {
        var hires = applications
            .Where(a => a.Stage == ApplicationStage.Hired)
            .GroupBy(a => a.JobId)
            .ToDictionary(g => g.Key, g => g.OrderBy(a => a.StageChangedOn).First());

        var result = new List<TimeToFill>();
        foreach (var job in jobs)
        {
            if (!hires.TryGetValue(job.Id, out var hire)) continue;
            var days = Math.Max(0, hire.StageChangedOn.DayNumber - job.OpenedOn.DayNumber);
            result.Add(new TimeToFill(job.Id, job.Title, job.Department, days));
        }

        return result.OrderBy(t => t.Days).ToList();
    }

    public double? Average(IEnumerable<TimeToFill> values)
    {
        var list = values.ToList();
        return list.Count == 0 ? null : Math.Round(list.Average(v => v.Days), 1);
    }

    public double? Median(IEnumerable<TimeToFill> values)
    {
        var list = values.Select(v => v.Days).OrderBy(d => d).ToList();
        if (list.Count == 0) return null;
        var middle = list.Count / 2;
        return list.Count % 2 == 1 ? list[middle] : Math.Round((list[middle - 1] + list[middle]) / 2.0, 1);
    }

    public IReadOnlyList<(string Department, double AverageDays, int Hires)> ByDepartment(IEnumerable<TimeToFill> values) =>
        values
            .GroupBy(v => v.Department)
            .Select(g => (g.Key, Math.Round(g.Average(v => v.Days), 1), g.Count()))
            .OrderBy(x => x.Item2)
            .ToList();

    /// <summary>Hires in the window ending on <paramref name="asOf"/>.</summary>
    public int HiresSince(IEnumerable<Application> applications, DateOnly asOf, int days) =>
        applications.Count(a => a.Stage == ApplicationStage.Hired && a.StageChangedOn.DayNumber >= asOf.DayNumber - days);
}
