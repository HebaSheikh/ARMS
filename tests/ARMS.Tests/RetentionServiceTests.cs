using ARMS.Core;

namespace ARMS.Tests;

public class RetentionServiceTests
{
    private static readonly DateOnly AsOf = new(2026, 12, 8);
    private readonly RetentionService _service = new();

    private static Candidate Person(string id, string lastActivity, bool consent, DateOnly? anonymised = null) =>
        new(id, "Person " + id, id.ToLowerInvariant() + "@example.com", "LinkedIn",
            DateOnly.Parse(lastActivity), DateOnly.Parse(lastActivity), consent, anonymised);

    [Fact]
    public void ARecentCandidateWithConsentIsKept()
    {
        var candidate = Person("C-1", "2026-12-01", consent: true);
        Assert.Null(_service.Reason(candidate, AsOf));
    }

    [Fact]
    public void SomeoneWithoutConsentGetsTheGracePeriod()
    {
        Assert.Null(_service.Reason(Person("C-1", "2026-11-28", consent: false), AsOf));
        Assert.Contains("No consent", _service.Reason(Person("C-1", "2026-10-29", consent: false), AsOf));
    }

    [Fact]
    public void TheRetentionWindowClosesAfterSevenHundredAndThirtyDays()
    {
        var inside = Person("C-1", "2024-12-15", consent: true);
        var outside = Person("C-2", "2024-11-01", consent: true);

        Assert.Null(_service.Reason(inside, AsOf));
        Assert.Contains("retention window", _service.Reason(outside, AsOf));
    }

    [Fact]
    public void AnAnonymisedCandidateIsNeverDueAgain()
    {
        var candidate = Person("C-1", "2020-01-01", consent: false, anonymised: new DateOnly(2021, 1, 1));
        Assert.Null(_service.Reason(candidate, AsOf));
        Assert.Empty(_service.DueForAnonymisation(new[] { candidate }, AsOf));
        Assert.Null(_service.DaysUntilDue(candidate, AsOf));
    }

    [Fact]
    public void DueListIsOldestActivityFirst()
    {
        var candidates = new[]
        {
            Person("C-1", "2026-10-01", consent: false),
            Person("C-2", "2024-01-01", consent: true),
            Person("C-3", "2026-12-05", consent: true)
        };

        var due = _service.DueForAnonymisation(candidates, AsOf);

        Assert.Equal(2, due.Count);
        Assert.Equal("C-2", due[0].Candidate.Id);
        Assert.Equal("C-1", due[1].Candidate.Id);
    }

    [Fact]
    public void AnonymisingStripsTheNameAndEmailAndKeepsTheRow()
    {
        var candidates = new[] { Person("C-1", "2024-01-01", consent: true), Person("C-2", "2026-12-01", consent: true) };

        var result = _service.Anonymise(candidates, AsOf);

        Assert.Equal(2, result.Count);
        Assert.Equal("Candidate C-1", result[0].FullName);
        Assert.Equal(string.Empty, result[0].Email);
        Assert.Equal(AsOf, result[0].AnonymisedOn);
        Assert.Equal("Person C-2", result[1].FullName);
    }

    [Fact]
    public void AnonymisingTwiceChangesNothingTheSecondTime()
    {
        var once = _service.Anonymise(new[] { Person("C-1", "2024-01-01", consent: true) }, AsOf);
        var twice = _service.Anonymise(once, AsOf);

        Assert.Equal(once, twice);
    }

    [Fact]
    public void DaysUntilDueUsesTheRightLimit()
    {
        Assert.Equal(10, _service.DaysUntilDue(Person("C-1", "2026-11-18", consent: false), AsOf));
        Assert.Equal(710, _service.DaysUntilDue(Person("C-2", "2026-11-18", consent: true), AsOf));
    }
}
