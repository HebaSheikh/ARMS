namespace ARMS.Core;

/// <summary>
/// The one place that decides what an application may do next. Everything else asks these rules
/// instead of writing stage changes by hand.
/// </summary>
public static class PipelineRules
{
    public static readonly ApplicationStage[] MainPath =
    {
        ApplicationStage.Applied,
        ApplicationStage.Screening,
        ApplicationStage.Interview,
        ApplicationStage.Offer,
        ApplicationStage.Hired
    };

    private static readonly Dictionary<ApplicationStage, ApplicationStage[]> Allowed = new()
    {
        [ApplicationStage.Applied] = new[] { ApplicationStage.Screening, ApplicationStage.Rejected, ApplicationStage.Withdrawn },
        [ApplicationStage.Screening] = new[] { ApplicationStage.Interview, ApplicationStage.Rejected, ApplicationStage.Withdrawn },
        [ApplicationStage.Interview] = new[] { ApplicationStage.Offer, ApplicationStage.Rejected, ApplicationStage.Withdrawn },
        [ApplicationStage.Offer] = new[] { ApplicationStage.Hired, ApplicationStage.Rejected, ApplicationStage.Withdrawn },
        [ApplicationStage.Hired] = Array.Empty<ApplicationStage>(),
        [ApplicationStage.Rejected] = Array.Empty<ApplicationStage>(),
        [ApplicationStage.Withdrawn] = Array.Empty<ApplicationStage>()
    };

    public static bool CanMove(ApplicationStage from, ApplicationStage to) => Allowed[from].Contains(to);

    public static bool IsTerminal(ApplicationStage stage) => Allowed[stage].Length == 0;

    /// <summary>Rejected, withdrawn and hired applications are out of the running.</summary>
    public static bool IsClosed(ApplicationStage stage) =>
        stage is ApplicationStage.Rejected or ApplicationStage.Withdrawn or ApplicationStage.Hired;

    public static IReadOnlyList<ApplicationStage> NextSteps(ApplicationStage from) => Allowed[from];

    /// <summary>Moves an application, or throws when the move is not allowed. Rejection needs a reason.</summary>
    public static Application Move(Application application, ApplicationStage to, DateOnly on, string? reason = null)
    {
        if (!CanMove(application.Stage, to))
            throw new InvalidOperationException($"An application at {application.Stage} cannot move to {to}.");

        if (to == ApplicationStage.Rejected && string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejecting an application needs a reason.", nameof(reason));

        var furthest = application.FurthestStage is null
            ? application.Stage
            : (StageIndex(application.FurthestStage.Value) >= StageIndex(application.Stage) ? application.FurthestStage.Value : application.Stage);

        if (StageIndex(to) > StageIndex(furthest)) furthest = to;

        return application with
        {
            Stage = to,
            StageChangedOn = on,
            RejectionReason = to == ApplicationStage.Rejected ? reason!.Trim() : null,
            FurthestStage = furthest
        };
    }

    public static int DaysInStage(Application application, DateOnly asOf) =>
        Math.Max(0, asOf.DayNumber - application.StageChangedOn.DayNumber);

    /// <summary>
    /// How far an application got, even if it was later rejected or withdrawn. This is what the
    /// funnel counts, so a rejection does not erase the stages the candidate had already passed.
    /// </summary>
    public static int ReachedIndex(Application application)
    {
        var current = StageIndex(application.Stage);
        if (application.FurthestStage is null) return current;
        return Math.Max(current, StageIndex(application.FurthestStage.Value));
    }

    /// <summary>Position on the main path, or -1 for a side exit (rejected, withdrawn).</summary>
    public static int StageIndex(ApplicationStage stage) => stage switch
    {
        ApplicationStage.Applied => 0,
        ApplicationStage.Screening => 1,
        ApplicationStage.Interview => 2,
        ApplicationStage.Offer => 3,
        ApplicationStage.Hired => 4,
        _ => -1
    };
}
