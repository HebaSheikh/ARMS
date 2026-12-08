using ARMS.Core;

namespace ARMS.Tests;

public class PipelineRulesTests
{
    private static Application At(ApplicationStage stage) =>
        new("A-1", "C-1", "J-1", stage, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 10));

    [Theory]
    [InlineData(ApplicationStage.Applied, ApplicationStage.Screening)]
    [InlineData(ApplicationStage.Screening, ApplicationStage.Interview)]
    [InlineData(ApplicationStage.Interview, ApplicationStage.Offer)]
    [InlineData(ApplicationStage.Offer, ApplicationStage.Hired)]
    public void TheMainPathMovesForwardOneStep(ApplicationStage from, ApplicationStage to) =>
        Assert.True(PipelineRules.CanMove(from, to));

    [Theory]
    [InlineData(ApplicationStage.Applied, ApplicationStage.Interview)]
    [InlineData(ApplicationStage.Applied, ApplicationStage.Hired)]
    [InlineData(ApplicationStage.Offer, ApplicationStage.Screening)]
    public void SkippingAStageIsRefused(ApplicationStage from, ApplicationStage to) =>
        Assert.False(PipelineRules.CanMove(from, to));

    [Theory]
    [InlineData(ApplicationStage.Hired)]
    [InlineData(ApplicationStage.Rejected)]
    [InlineData(ApplicationStage.Withdrawn)]
    public void ClosedStagesGoNowhere(ApplicationStage stage)
    {
        Assert.True(PipelineRules.IsTerminal(stage));
        Assert.Empty(PipelineRules.NextSteps(stage));
    }

    [Fact]
    public void AnyoneStillInThePipelineCanBeRejectedOrWithdrawn()
    {
        foreach (var stage in new[] { ApplicationStage.Applied, ApplicationStage.Screening, ApplicationStage.Interview, ApplicationStage.Offer })
        {
            Assert.True(PipelineRules.CanMove(stage, ApplicationStage.Rejected));
            Assert.True(PipelineRules.CanMove(stage, ApplicationStage.Withdrawn));
        }
    }

    [Fact]
    public void RejectingNeedsAReason()
    {
        var application = At(ApplicationStage.Screening);
        var error = Assert.Throws<ArgumentException>(() =>
            PipelineRules.Move(application, ApplicationStage.Rejected, new DateOnly(2026, 2, 1)));
        Assert.Contains("reason", error.Message);
    }

    [Fact]
    public void RejectingWithAReasonRecordsIt()
    {
        var moved = PipelineRules.Move(At(ApplicationStage.Interview), ApplicationStage.Rejected, new DateOnly(2026, 2, 1), "  Wrong craft  ");
        Assert.Equal(ApplicationStage.Rejected, moved.Stage);
        Assert.Equal("Wrong craft", moved.RejectionReason);
        Assert.Equal(new DateOnly(2026, 2, 1), moved.StageChangedOn);
    }

    [Fact]
    public void MovingPastTheEndThrows()
    {
        Assert.Throws<InvalidOperationException>(() =>
            PipelineRules.Move(At(ApplicationStage.Hired), ApplicationStage.Offer, new DateOnly(2026, 2, 1)));
    }

    [Fact]
    public void DaysInStageCountsToTheGivenDate()
    {
        Assert.Equal(21, PipelineRules.DaysInStage(At(ApplicationStage.Screening), new DateOnly(2026, 1, 31)));
    }

    [Fact]
    public void DaysInStageNeverGoesNegative()
    {
        Assert.Equal(0, PipelineRules.DaysInStage(At(ApplicationStage.Screening), new DateOnly(2025, 12, 1)));
    }

    [Theory]
    [InlineData(ApplicationStage.Applied, 0)]
    [InlineData(ApplicationStage.Hired, 4)]
    [InlineData(ApplicationStage.Rejected, -1)]
    [InlineData(ApplicationStage.Withdrawn, -1)]
    public void StageIndexPlacesSideExitsOffThePath(ApplicationStage stage, int expected) =>
        Assert.Equal(expected, PipelineRules.StageIndex(stage));
}
