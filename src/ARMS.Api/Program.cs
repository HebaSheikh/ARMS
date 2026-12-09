using ARMS.Core;
using ARMS.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite keeps the API runnable with nothing installed. Swap UseSqlite for UseSqlServer and
// nothing else in this file changes.
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=arms.db";

// SQLite is the default so the API runs with nothing installed. Set Database:Provider to
// "SqlServer" (and give a SQL Server connection string) to run the same model on SQL Server;
// that path applies the migrations in Migrations/SqlServer instead of creating the schema.
var useSqlServer = string.Equals(builder.Configuration["Database:Provider"], "SqlServer", StringComparison.OrdinalIgnoreCase)
                   || connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<ArmsDbContext>(options =>
{
    if (useSqlServer)
    {
        options.UseSqlServer(connectionString);
    }
    else
    {
        options.UseSqlite(connectionString);
    }
});

builder.Services.AddSingleton<FunnelService>();
builder.Services.AddSingleton<TimeToFillService>();
builder.Services.AddSingleton<RetentionService>();
builder.Services.AddSingleton<ScoringService>();
builder.Services.AddSingleton<FeeService>();
builder.Services.AddSingleton<DashboardService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ArmsDbContext>();
    if (useSqlServer)
    {
        db.Database.Migrate();
    }
    else
    {
        db.Database.EnsureCreated();
    }
    SeedData.EnsureSeeded(db);
}

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "ARMS.Api" }));

app.MapGet("/api/agency", () => Results.Ok(new
{
    name = SampleAgency.Name,
    description = SampleAgency.Description,
    snapshotDate = SampleAgency.AsOf,
    dataIsFictional = true
}));

app.MapGet("/api/jobs", async (ArmsDbContext db, bool? openOnly) =>
{
    var jobs = await db.Jobs.OrderBy(j => j.OpenedOn).ToListAsync();
    return Results.Ok(openOnly == true ? jobs.Where(j => j.IsOpen) : jobs);
});

app.MapGet("/api/jobs/{id}", async (string id, ArmsDbContext db) =>
{
    var job = await db.Jobs.FindAsync(id);
    return job is null ? Results.NotFound(new { error = $"No job '{id}'." }) : Results.Ok(job);
});

app.MapGet("/api/candidates", async (ArmsDbContext db) =>
{
    var candidates = await db.Candidates.OrderBy(c => c.Id).ToListAsync();
    // An anonymised record keeps its row so the counts stay honest, but carries no personal data.
    return Results.Ok(candidates.Select(c => new
    {
        c.Id,
        c.FullName,
        Email = c.IsAnonymised ? null : c.Email,
        c.Source,
        c.AddedOn,
        c.LastActivityOn,
        c.GdprConsent,
        c.AnonymisedOn
    }));
});

app.MapGet("/api/applications", async (string? jobId, ArmsDbContext db) =>
{
    var applications = await db.Applications.OrderBy(a => a.Id).ToListAsync();
    return Results.Ok(jobId is null ? applications : applications.Where(a => a.JobId == jobId));
});

app.MapPost("/api/applications/{id}/move", async (string id, MoveRequest request, ArmsDbContext db) =>
{
    var application = await db.Applications.FindAsync(id);
    if (application is null) return Results.NotFound(new { error = $"No application '{id}'." });

    try
    {
        var moved = PipelineRules.Move(application, request.Stage, request.On ?? SampleAgency.AsOf, request.Reason);
        db.Applications.Update(moved);
        await db.SaveChangesAsync();
        return Results.Ok(moved);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message, allowed = PipelineRules.NextSteps(application.Stage) });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/api/funnel", async (string? jobId, ArmsDbContext db, FunnelService funnel) =>
{
    var applications = await db.Applications.ToListAsync();
    return Results.Ok(new
    {
        jobId,
        steps = funnel.Build(applications, jobId),
        weakestStep = funnel.WeakestStep(applications)
    });
});

app.MapGet("/api/time-to-fill", async (ArmsDbContext db, TimeToFillService timeToFill) =>
{
    var jobs = await db.Jobs.ToListAsync();
    var applications = await db.Applications.ToListAsync();
    var perJob = timeToFill.PerJob(jobs, applications);
    return Results.Ok(new
    {
        perJob,
        averageDays = timeToFill.Average(perJob),
        medianDays = timeToFill.Median(perJob),
        byDepartment = timeToFill.ByDepartment(perJob),
        hiresLast90Days = timeToFill.HiresSince(applications, SampleAgency.AsOf, 90)
    });
});

app.MapGet("/api/retention/due", async (ArmsDbContext db, RetentionService retention) =>
{
    var candidates = await db.Candidates.ToListAsync();
    return Results.Ok(new
    {
        asOf = SampleAgency.AsOf,
        retentionDays = RetentionService.RetentionDays,
        noConsentGraceDays = RetentionService.NoConsentGraceDays,
        due = retention.DueForAnonymisation(candidates, SampleAgency.AsOf)
            .Select(f => new { f.Candidate.Id, f.Candidate.FullName, f.Candidate.LastActivityOn, f.Reason })
    });
});

app.MapPost("/api/retention/anonymise", async (ArmsDbContext db, RetentionService retention) =>
{
    var candidates = await db.Candidates.ToListAsync();
    var anonymised = retention.Anonymise(candidates, SampleAgency.AsOf);
    var changed = anonymised.Where((c, i) => c != candidates[i]).ToList();

    foreach (var candidate in changed) db.Candidates.Update(candidate);
    await db.SaveChangesAsync();

    return Results.Ok(new { anonymised = changed.Count, candidates = anonymised.Count });
});

app.MapGet("/api/dashboard", async (ArmsDbContext db, DashboardService dashboard, TimeToFillService timeToFill, FeeService fees) =>
{
    var jobs = await db.Jobs.ToListAsync();
    var candidates = await db.Candidates.ToListAsync();
    var applications = await db.Applications.ToListAsync();
    var placements = await db.Placements.ToListAsync();

    return Results.Ok(new
    {
        snapshot = dashboard.Summarise(jobs, candidates, applications, SampleAgency.AsOf),
        stageCounts = dashboard.StageCounts(applications),
        fees = new
        {
            placements = placements.Count,
            total = fees.Total(placements),
            detail = placements.Select(p => new { p.Id, p.JobId, fee = fees.Calculate(p.AnnualSalary) })
        }
    });
});

app.Run();

public sealed record MoveRequest(ApplicationStage Stage, DateOnly? On, string? Reason);
