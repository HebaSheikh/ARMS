namespace ARMS.Core;

/// <summary>Where an application sits in the recruitment pipeline.</summary>
public enum ApplicationStage
{
    Applied = 0,
    Screening = 1,
    Interview = 2,
    Offer = 3,
    Hired = 4,
    Rejected = 5,
    Withdrawn = 6
}

public sealed record Candidate(
    string Id,
    string FullName,
    string Email,
    string Source,
    DateOnly AddedOn,
    DateOnly LastActivityOn,
    bool GdprConsent,
    DateOnly? AnonymisedOn = null)
{
    public bool IsAnonymised => AnonymisedOn is not null;

    /// <summary>Removes the personal fields and keeps the record so counts stay correct.</summary>
    public Candidate Anonymise(DateOnly on) => this with
    {
        FullName = $"Candidate {Id}",
        Email = string.Empty,
        AnonymisedOn = on
    };
}

public sealed record Job(
    string Id,
    string Title,
    string Department,
    string Location,
    int Openings,
    DateOnly OpenedOn,
    DateOnly? ClosedOn = null)
{
    public bool IsOpen => ClosedOn is null;
}

public sealed record Application(
    string Id,
    string CandidateId,
    string JobId,
    ApplicationStage Stage,
    DateOnly AppliedOn,
    DateOnly StageChangedOn,
    string? RejectionReason = null,
    ApplicationStage? FurthestStage = null);

public sealed record Interview(
    string Id,
    string ApplicationId,
    DateOnly HeldOn,
    string Interviewer,
    int Score,
    string? Notes = null);

public sealed record Placement(
    string Id,
    string ApplicationId,
    string JobId,
    string CandidateId,
    DateOnly StartOn,
    decimal AnnualSalary);
