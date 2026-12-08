using ARMS.Core;

namespace ARMS.Tests;

public class SampleAgencyTests
{
    [Fact]
    public void EveryApplicationPointsAtAKnownCandidateAndJob()
    {
        var candidates = SampleAgency.Candidates().Select(c => c.Id).ToHashSet();
        var jobs = SampleAgency.Jobs().Select(j => j.Id).ToHashSet();

        foreach (var application in SampleAgency.Applications())
        {
            Assert.Contains(application.CandidateId, candidates);
            Assert.Contains(application.JobId, jobs);
        }
    }

    [Fact]
    public void EveryPlacementBelongsToAHiredApplication()
    {
        var applications = SampleAgency.Applications().ToDictionary(a => a.Id);

        foreach (var placement in SampleAgency.Placements())
        {
            Assert.True(applications.ContainsKey(placement.ApplicationId));
            var application = applications[placement.ApplicationId];
            Assert.Equal(ApplicationStage.Hired, application.Stage);
            Assert.Equal(application.JobId, placement.JobId);
            Assert.Equal(application.CandidateId, placement.CandidateId);
        }
    }

    [Fact]
    public void EveryHireHasAPlacement()
    {
        var placements = SampleAgency.Placements().Select(p => p.ApplicationId).ToHashSet();

        foreach (var application in SampleAgency.Applications().Where(a => a.Stage == ApplicationStage.Hired))
        {
            Assert.Contains(application.Id, placements);
        }
    }

    [Fact]
    public void RejectedApplicationsAlwaysCarryAReason()
    {
        foreach (var application in SampleAgency.Applications().Where(a => a.Stage == ApplicationStage.Rejected))
        {
            Assert.False(string.IsNullOrWhiteSpace(application.RejectionReason));
        }
    }

    [Fact]
    public void NothingHappensAfterTheSnapshotDate()
    {
        foreach (var application in SampleAgency.Applications())
        {
            Assert.True(application.AppliedOn <= SampleAgency.AsOf);
            Assert.True(application.StageChangedOn <= SampleAgency.AsOf);
            Assert.True(application.StageChangedOn >= application.AppliedOn);
        }
    }

    [Fact]
    public void EveryInterviewBelongsToAnApplication()
    {
        var applications = SampleAgency.Applications().Select(a => a.Id).ToHashSet();

        foreach (var interview in SampleAgency.Interviews())
        {
            Assert.Contains(interview.ApplicationId, applications);
            Assert.InRange(interview.Score, 1, 5);
        }
    }

    [Fact]
    public void TheFunnelNeverGoesUp()
    {
        var steps = new FunnelService().Build(SampleAgency.Applications());

        for (var i = 1; i < steps.Count; i++)
        {
            Assert.True(steps[i].Reached <= steps[i - 1].Reached);
        }
    }

    [Fact]
    public void TheSampleDataHasSomethingToShow()
    {
        Assert.True(SampleAgency.Jobs().Count >= 6);
        Assert.True(SampleAgency.Candidates().Count >= 15);
        Assert.True(SampleAgency.Placements().Count >= 3);
        Assert.Contains(SampleAgency.Candidates(), c => !c.GdprConsent);
        Assert.Contains(SampleAgency.Candidates(),
            c => c.LastActivityOn < SampleAgency.AsOf.AddDays(-RetentionService.RetentionDays));
    }
}
