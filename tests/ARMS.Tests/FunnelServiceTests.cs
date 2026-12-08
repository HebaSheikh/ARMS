using ARMS.Core;

namespace ARMS.Tests;

public class FunnelServiceTests
{
    private readonly FunnelService _funnel = new();

    private static Application App(string id, ApplicationStage stage, string jobId = "J-1", string changed = "2026-01-10", ApplicationStage? furthest = null) =>
        new(id, "C-" + id, jobId, stage, new DateOnly(2026, 1, 1), DateOnly.Parse(changed), null, furthest);

    [Fact]
    public void ReachedCountsEveryoneAtOrBeyondTheStage()
    {
        var applications = new[]
        {
            App("1", ApplicationStage.Applied),
            App("2", ApplicationStage.Screening),
            App("3", ApplicationStage.Interview),
            App("4", ApplicationStage.Hired)
        };

        var steps = _funnel.Build(applications);

        Assert.Equal(4, steps[0].Reached);   // applied
        Assert.Equal(3, steps[1].Reached);   // screening
        Assert.Equal(2, steps[2].Reached);   // interview
        Assert.Equal(1, steps[4].Reached);   // hired
    }

    [Fact]
    public void RejectedApplicationsStillCountForStagesTheyReached()
    {
        var applications = new[]
        {
            App("1", ApplicationStage.Rejected, furthest: ApplicationStage.Screening),
            App("2", ApplicationStage.Applied)
        };

        var steps = _funnel.Build(applications);

        Assert.Equal(2, steps[0].Reached);
        Assert.Equal(1, steps[1].Reached);
        Assert.Equal(0, steps[2].Reached);
    }

    [Fact]
    public void ConversionIsRelativeToTheStepBefore()
    {
        var applications = new[]
        {
            App("1", ApplicationStage.Screening),
            App("2", ApplicationStage.Screening),
            App("3", ApplicationStage.Interview),
            App("4", ApplicationStage.Interview)
        };

        var steps = _funnel.Build(applications);

        Assert.Null(steps[0].ConversionFromPrevious);
        Assert.Equal(0.5, steps[2].ConversionFromPrevious);
    }

    [Fact]
    public void AnEmptyFunnelHasZeroCountsAndNoConversions()
    {
        var steps = _funnel.Build(Array.Empty<Application>());

        Assert.All(steps, s => Assert.Equal(0, s.Reached));
        Assert.All(steps, s => Assert.Null(s.ConversionFromPrevious));
        Assert.Null(_funnel.WeakestStep(Array.Empty<Application>()));
    }

    [Fact]
    public void AJobFilterOnlyCountsThatJobsApplications()
    {
        var applications = new[]
        {
            App("1", ApplicationStage.Interview, "J-1"),
            App("2", ApplicationStage.Applied, "J-2")
        };

        var steps = _funnel.Build(applications, "J-2");

        Assert.Equal(1, steps[0].Reached);
        Assert.Equal(0, steps[1].Reached);
    }

    [Fact]
    public void TheWeakestStepIsTheLowestConversion()
    {
        var applications = new[]
        {
            App("1", ApplicationStage.Screening),
            App("2", ApplicationStage.Screening),
            App("3", ApplicationStage.Screening),
            App("4", ApplicationStage.Interview)
        };

        var weakest = _funnel.WeakestStep(applications);

        Assert.NotNull(weakest);
        Assert.Equal("Interview", weakest!.Stage);
    }

    [Fact]
    public void StalledFindsOpenApplicationsOlderThanTheLimit()
    {
        var applications = new[]
        {
            App("1", ApplicationStage.Screening, changed: "2026-01-01"),
            App("2", ApplicationStage.Screening, changed: "2026-01-29"),
            App("3", ApplicationStage.Rejected, changed: "2025-12-01")
        };

        var stalled = _funnel.Stalled(applications, new DateOnly(2026, 1, 31), staleAfterDays: 14);

        Assert.Single(stalled);
        Assert.Equal("1", stalled[0].Id);
    }
}
