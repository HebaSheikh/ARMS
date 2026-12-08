using ARMS.Core;

namespace ARMS.Tests;

public class ScoringServiceTests
{
    private readonly ScoringService _service = new();

    private static Interview Score(string id, int score) =>
        new(id, "A-1", new DateOnly(2026, 11, 1), "Interviewer", score);

    [Fact]
    public void NoInterviewsMeansNoVerdict()
    {
        var summary = _service.Summarise(Array.Empty<Interview>());
        Assert.Null(summary.Average);
        Assert.False(summary.OfferEligible);
    }

    [Fact]
    public void OneStrongInterviewIsNotEnoughForAnOffer()
    {
        var summary = _service.Summarise(new[] { Score("I-1", 5) });
        Assert.False(summary.OfferEligible);
        Assert.Contains("Only 1 interview", summary.Reason);
    }

    [Fact]
    public void ALowScoreRulesOutAnOfferWhateverTheAverage()
    {
        var summary = _service.Summarise(new[] { Score("I-1", 5), Score("I-2", 1) });
        Assert.False(summary.OfferEligible);
        Assert.Contains("below 2", summary.Reason);
    }

    [Fact]
    public void AnAverageUnderThreeAndAHalfIsNotEnough()
    {
        var summary = _service.Summarise(new[] { Score("I-1", 3), Score("I-2", 3) });
        Assert.False(summary.OfferEligible);
        Assert.Equal(3.0, summary.Average);
    }

    [Fact]
    public void TwoGoodInterviewsMakeAnOfferEligible()
    {
        var summary = _service.Summarise(new[] { Score("I-1", 4), Score("I-2", 3) });
        Assert.True(summary.OfferEligible);
        Assert.Equal(3.5, summary.Average);
    }

    [Fact]
    public void TheAverageIsRoundedToTwoPlaces()
    {
        var summary = _service.Summarise(new[] { Score("I-1", 4), Score("I-2", 4), Score("I-3", 5) });
        Assert.Equal(4.33, summary.Average);
        Assert.Equal(3, summary.Interviews);
    }
}
