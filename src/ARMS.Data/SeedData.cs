using ARMS.Core;

namespace ARMS.Data;

/// <summary>Fills an empty database with the invented agency from <see cref="SampleAgency"/>.</summary>
public static class SeedData
{
    public static bool EnsureSeeded(ArmsDbContext db)
    {
        if (db.Jobs.Any()) return false;

        db.Jobs.AddRange(SampleAgency.Jobs());
        db.Candidates.AddRange(SampleAgency.Candidates());
        db.SaveChanges();

        db.Applications.AddRange(SampleAgency.Applications());
        db.SaveChanges();

        db.Interviews.AddRange(SampleAgency.Interviews());
        db.Placements.AddRange(SampleAgency.Placements());
        db.SaveChanges();

        return true;
    }
}
