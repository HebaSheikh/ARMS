namespace ARMS.Core;

/// <summary>
/// The invented agency the demo and the API seed run on. Every name, date and salary here is
/// made up for this project. The snapshot date is fixed so the numbers in the demo never drift.
/// </summary>
public static class SampleAgency
{
    public const string Name = "Nile Talent Partners";
    public const string Description = "An invented recruitment agency: the sample data behind this project.";
    public static readonly DateOnly AsOf = new(2026, 12, 8);

    public static IReadOnlyList<Job> Jobs() => new[]
    {
        new Job("J-1001", "Senior Backend Engineer", "Engineering", "Cairo", 2, new DateOnly(2026, 8, 4)),
        new Job("J-1002", "Data Analyst", "Data", "Cairo", 1, new DateOnly(2026, 8, 18), new DateOnly(2026, 11, 5)),
        new Job("J-1003", "Product Designer", "Design", "Remote", 1, new DateOnly(2026, 9, 1)),
        new Job("J-1004", "QA Engineer", "Engineering", "Giza", 1, new DateOnly(2026, 9, 15)),
        new Job("J-1005", "HR Coordinator", "People", "Cairo", 1, new DateOnly(2026, 7, 21), new DateOnly(2026, 10, 2)),
        new Job("J-1006", "Finance Analyst", "Finance", "Cairo", 1, new DateOnly(2026, 6, 10), new DateOnly(2026, 9, 8)),
        new Job("J-1007", "DevOps Engineer", "Engineering", "Remote", 1, new DateOnly(2026, 10, 6)),
        new Job("J-1008", "Marketing Lead", "Marketing", "Cairo", 1, new DateOnly(2026, 10, 20))
    };

    public static IReadOnlyList<Candidate> Candidates() => new[]
    {
        new Candidate("C-01", "Layla Hassan", "layla.hassan@example.com", "Referral", new DateOnly(2026, 8, 6), new DateOnly(2026, 11, 16), true),
        new Candidate("C-02", "Omar Fathy", "omar.fathy@example.com", "LinkedIn", new DateOnly(2026, 8, 8), new DateOnly(2026, 10, 2), true),
        new Candidate("C-03", "Nour Adel", "nour.adel@example.com", "Job board", new DateOnly(2026, 8, 12), new DateOnly(2026, 9, 5), true),
        new Candidate("C-04", "Karim Mostafa", "karim.mostafa@example.com", "LinkedIn", new DateOnly(2026, 6, 12), new DateOnly(2026, 9, 5), true),
        new Candidate("C-05", "Salma Youssef", "salma.youssef@example.com", "Agency site", new DateOnly(2026, 9, 3), new DateOnly(2026, 11, 28), true),
        new Candidate("C-06", "Youssef Ibrahim", "youssef.ibrahim@example.com", "Referral", new DateOnly(2026, 9, 5), new DateOnly(2026, 11, 25), true),
        new Candidate("C-07", "Mariam Adel", "mariam.adel@example.com", "LinkedIn", new DateOnly(2026, 8, 22), new DateOnly(2026, 10, 15), true),
        new Candidate("C-08", "Ahmed Samir", "ahmed.samir@example.com", "Job board", new DateOnly(2026, 9, 16), new DateOnly(2026, 9, 24), false),
        new Candidate("C-09", "Dina Farouk", "dina.farouk@example.com", "Referral", new DateOnly(2026, 7, 24), new DateOnly(2026, 9, 30), true),
        new Candidate("C-10", "Hany Rashad", "hany.rashad@example.com", "LinkedIn", new DateOnly(2026, 10, 2), new DateOnly(2026, 11, 30), true),
        new Candidate("C-11", "Rana Kamal", "rana.kamal@example.com", "Agency site", new DateOnly(2026, 10, 4), new DateOnly(2026, 11, 30), true),
        new Candidate("C-12", "Tarek Nabil", "tarek.nabil@example.com", "LinkedIn", new DateOnly(2026, 8, 20), new DateOnly(2026, 11, 2), true),
        new Candidate("C-13", "Hala Zaki", "hala.zaki@example.com", "Job board", new DateOnly(2026, 10, 9), new DateOnly(2026, 11, 20), true),
        new Candidate("C-14", "Sherif Amin", "sherif.amin@example.com", "Referral", new DateOnly(2026, 10, 13), new DateOnly(2026, 10, 13), true),
        new Candidate("C-15", "Aya Magdy", "aya.magdy@example.com", "LinkedIn", new DateOnly(2026, 10, 16), new DateOnly(2026, 12, 2), true),
        new Candidate("C-16", "Mostafa Ezz", "mostafa.ezz@example.com", "Agency site", new DateOnly(2026, 10, 20), new DateOnly(2026, 11, 5), false),
        new Candidate("C-17", "Nada Fouad", "nada.fouad@example.com", "LinkedIn", new DateOnly(2026, 7, 28), new DateOnly(2026, 8, 30), true),
        new Candidate("C-18", "Bassem Ashraf", "bassem.ashraf@example.com", "Job board", new DateOnly(2026, 11, 3), new DateOnly(2026, 11, 21), true),
        new Candidate("C-19", "Yara Sultan", "yara.sultan@example.com", "Referral", new DateOnly(2026, 11, 6), new DateOnly(2026, 12, 4), true),
        new Candidate("C-20", "Ziad Hakim", "ziad.hakim@example.com", "LinkedIn", new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 10), true),
        new Candidate("C-21", "Farida Nour", "farida.nour@example.com", "Agency site", new DateOnly(2026, 6, 20), new DateOnly(2026, 7, 15), true),
        new Candidate("C-22", "Amr Sobhy", "amr.sobhy@example.com", "Job board", new DateOnly(2024, 9, 10), new DateOnly(2024, 10, 1), true),
        new Candidate("C-23", "Kareem Adel", "kareem.adel@example.com", "Referral", new DateOnly(2026, 10, 22), new DateOnly(2026, 11, 12), true)
    };

    public static IReadOnlyList<Application> Applications() => new[]
    {
        App("A-01", "C-01", "J-1001", ApplicationStage.Hired, "2026-08-06", "2026-11-16"),
        App("A-02", "C-02", "J-1001", ApplicationStage.Rejected, "2026-08-08", "2026-10-02", "Strong on backend, weaker on distributed systems.", ApplicationStage.Interview),
        App("A-03", "C-03", "J-1001", ApplicationStage.Withdrawn, "2026-08-12", "2026-09-05", furthest: ApplicationStage.Applied),
        App("A-04", "C-06", "J-1001", ApplicationStage.Interview, "2026-09-05", "2026-11-25"),
        App("A-05", "C-10", "J-1001", ApplicationStage.Screening, "2026-10-02", "2026-11-30"),
        App("A-06", "C-14", "J-1001", ApplicationStage.Applied, "2026-10-13", "2026-10-13"),
        App("A-07", "C-12", "J-1002", ApplicationStage.Hired, "2026-08-20", "2026-11-02"),
        App("A-08", "C-07", "J-1002", ApplicationStage.Rejected, "2026-08-22", "2026-10-15", "Wanted a data engineering role, not analysis.", ApplicationStage.Screening),
        App("A-09", "C-13", "J-1002", ApplicationStage.Interview, "2026-10-09", "2026-11-20"),
        App("A-10", "C-19", "J-1002", ApplicationStage.Screening, "2026-11-06", "2026-11-22"),
        App("A-11", "C-05", "J-1003", ApplicationStage.Offer, "2026-09-03", "2026-11-28"),
        App("A-12", "C-11", "J-1003", ApplicationStage.Interview, "2026-10-04", "2026-11-30"),
        App("A-13", "C-15", "J-1003", ApplicationStage.Rejected, "2026-10-16", "2026-12-02", "Portfolio was strong, but no B2B product work.", ApplicationStage.Interview),
        App("A-14", "C-08", "J-1004", ApplicationStage.Rejected, "2026-09-16", "2026-09-24", "Withdrew consent during screening.", ApplicationStage.Screening),
        App("A-15", "C-16", "J-1004", ApplicationStage.Screening, "2026-10-20", "2026-11-05"),
        App("A-16", "C-18", "J-1004", ApplicationStage.Interview, "2026-11-03", "2026-11-21"),
        App("A-17", "C-20", "J-1004", ApplicationStage.Applied, "2026-11-10", "2026-11-10"),
        App("A-18", "C-09", "J-1005", ApplicationStage.Hired, "2026-07-24", "2026-09-30"),
        App("A-19", "C-17", "J-1005", ApplicationStage.Rejected, "2026-07-28", "2026-08-30", "Hired someone with more payroll experience.", ApplicationStage.Screening),
        App("A-20", "C-04", "J-1006", ApplicationStage.Hired, "2026-06-12", "2026-09-05"),
        App("A-21", "C-21", "J-1006", ApplicationStage.Withdrawn, "2026-06-20", "2026-07-15", furthest: ApplicationStage.Applied),
        App("A-22", "C-06", "J-1007", ApplicationStage.Interview, "2026-10-08", "2026-11-25"),
        App("A-23", "C-10", "J-1007", ApplicationStage.Rejected, "2026-10-20", "2026-11-30", "No production Kubernetes experience.", ApplicationStage.Screening),
        App("A-24", "C-22", "J-1007", ApplicationStage.Applied, "2026-10-07", "2026-10-07"),
        App("A-25", "C-23", "J-1008", ApplicationStage.Screening, "2026-10-22", "2026-11-12"),
        App("A-26", "C-05", "J-1008", ApplicationStage.Rejected, "2026-11-01", "2026-11-28", "Right craft, wrong seniority for a lead role.", ApplicationStage.Screening),
        App("A-27", "C-19", "J-1008", ApplicationStage.Interview, "2026-11-10", "2026-12-04")
    };

    public static IReadOnlyList<Interview> Interviews() => new[]
    {
        Interview1("I-01", "A-01", "2026-09-02", "Screening call, strong systems background.", 4),
        Interview1("I-02", "A-01", "2026-09-18", "Design discussion on a payments service.", 5),
        Interview1("I-03", "A-01", "2026-10-06", "Final panel with the engineering lead.", 4),
        Interview1("I-04", "A-04", "2026-10-22", "Good depth on message queues.", 4),
        Interview1("I-05", "A-04", "2026-11-19", "Struggled with the concurrency question.", 3),
        Interview1("I-06", "A-07", "2026-09-10", "Clear on SQL and reporting.", 4),
        Interview1("I-07", "A-07", "2026-10-02", "Walked through a dashboard rebuild.", 4),
        Interview1("I-08", "A-09", "2026-11-18", "Solid, needs a second interview.", 3),
        Interview1("I-09", "A-11", "2026-10-08", "Portfolio review.", 4),
        Interview1("I-10", "A-11", "2026-10-29", "Design exercise with the product team.", 4),
        Interview1("I-11", "A-11", "2026-11-24", "Founder conversation.", 5),
        Interview1("I-12", "A-12", "2026-11-26", "First design interview.", 3),
        Interview1("I-13", "A-12", "2026-11-30", "Follow-up with the design lead.", 4),
        Interview1("I-14", "A-16", "2026-11-19", "Test automation walkthrough.", 4),
        Interview1("I-15", "A-18", "2026-08-14", "Payroll and HRIS experience.", 5),
        Interview1("I-16", "A-18", "2026-09-11", "Scenario exercise with the people team.", 4),
        Interview1("I-17", "A-20", "2026-07-02", "Modelling test.", 4),
        Interview1("I-18", "A-20", "2026-08-13", "Panel with the finance director.", 3),
        Interview1("I-19", "A-22", "2026-11-05", "Infrastructure deep dive.", 2),
        Interview1("I-20", "A-22", "2026-11-24", "Incident response scenario.", 3),
        Interview1("I-21", "A-27", "2026-12-03", "Campaign planning exercise.", 4)
    };

    public static IReadOnlyList<Placement> Placements() => new[]
    {
        new Placement("P-01", "A-01", "J-1001", "C-01", new DateOnly(2026, 12, 1), 145_000m),
        new Placement("P-02", "A-07", "J-1002", "C-12", new DateOnly(2026, 11, 16), 78_000m),
        new Placement("P-03", "A-18", "J-1005", "C-09", new DateOnly(2026, 10, 12), 54_000m),
        new Placement("P-04", "A-20", "J-1006", "C-04", new DateOnly(2026, 9, 15), 96_000m)
    };

    private static Application App(string id, string candidateId, string jobId, ApplicationStage stage, string applied, string changed, string? reason = null, ApplicationStage? furthest = null) =>
        new(id, candidateId, jobId, stage, DateOnly.Parse(applied), DateOnly.Parse(changed), reason, furthest);

    private static Interview Interview1(string id, string applicationId, string heldOn, string notes, int score) =>
        new(id, applicationId, DateOnly.Parse(heldOn), "Interviewer " + id, score, notes);
}
