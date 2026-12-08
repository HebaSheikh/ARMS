using ARMS.Core;

namespace ARMS.Tests;

public class TimeToFillServiceTests
{
    private readonly TimeToFillService _service = new();

    private static Job Job(string id, string department, string opened, string? closed = null) =>
        new(id, "Role " + id, department, "Cairo", 1, DateOnly.Parse(opened), closed is null ? null : DateOnly.Parse(closed));

    private static Application Hire(string id, string jobId, string hiredOn) =>
        new(id, "C-" + id, jobId, ApplicationStage.Hired, new DateOnly(2026, 1, 1), DateOnly.Parse(hiredOn));

    [Fact]
    public void DaysAreCountedFromOpeningToFirstHire()
    {
        var rows = _service.PerJob(new[] { Job("J-1", "Engineering", "2026-01-01") }, new[] { Hire("A-1", "J-1", "2026-02-10") });

        Assert.Single(rows);
        Assert.Equal(40, rows[0].Days);
    }

    [Fact]
    public void TheFirstHireCountsWhenAJobHasMoreThanOne()
    {
        var rows = _service.PerJob(
            new[] { Job("J-1", "Engineering", "2026-01-01") },
            new[] { Hire("A-2", "J-1", "2026-03-01"), Hire("A-1", "J-1", "2026-02-01") });

        Assert.Equal(31, rows[0].Days);
    }

    [Fact]
    public void JobsWithoutAHireAreLeftOut()
    {
        var rows = _service.PerJob(new[] { Job("J-1", "Engineering", "2026-01-01") }, Array.Empty<Application>());

        Assert.Empty(rows);
        Assert.Null(_service.Average(rows));
        Assert.Null(_service.Median(rows));
    }

    [Fact]
    public void AverageAndMedianAreBothReported()
    {
        var rows = new[]
        {
            new TimeToFill("J-1", "A", "Engineering", 10),
            new TimeToFill("J-2", "B", "Engineering", 20),
            new TimeToFill("J-3", "C", "Design", 60)
        };

        Assert.Equal(30.0, _service.Average(rows));
        Assert.Equal(20.0, _service.Median(rows));
    }

    [Fact]
    public void TheMedianOfAnEvenSetAveragesTheMiddleTwo()
    {
        var rows = new[]
        {
            new TimeToFill("J-1", "A", "Engineering", 10),
            new TimeToFill("J-2", "B", "Engineering", 20),
            new TimeToFill("J-3", "C", "Design", 30),
            new TimeToFill("J-4", "D", "Design", 40)
        };

        Assert.Equal(25.0, _service.Median(rows));
    }

    [Fact]
    public void DepartmentsAreAveragedSeparately()
    {
        var rows = new[]
        {
            new TimeToFill("J-1", "A", "Engineering", 10),
            new TimeToFill("J-2", "B", "Engineering", 30),
            new TimeToFill("J-3", "C", "Design", 50)
        };

        var byDepartment = _service.ByDepartment(rows);

        Assert.Equal(2, byDepartment.Count);
        Assert.Equal("Engineering", byDepartment[0].Department);
        Assert.Equal(20.0, byDepartment[0].AverageDays);
        Assert.Equal(2, byDepartment[0].Hires);
    }

    [Fact]
    public void HiresSinceOnlyCountsTheWindow()
    {
        var applications = new[]
        {
            Hire("A-1", "J-1", "2026-11-01"),
            Hire("A-2", "J-1", "2026-06-01"),
            new Application("A-3", "C-3", "J-1", ApplicationStage.Offer, new DateOnly(2026, 1, 1), new DateOnly(2026, 11, 20))
        };

        Assert.Equal(1, _service.HiresSince(applications, new DateOnly(2026, 12, 8), 90));
    }
}
