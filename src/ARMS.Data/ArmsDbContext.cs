using ARMS.Core;
using Microsoft.EntityFrameworkCore;

namespace ARMS.Data;

public sealed class ArmsDbContext : DbContext
{
    public ArmsDbContext(DbContextOptions<ArmsDbContext> options) : base(options) { }

    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Placement> Placements => Set<Placement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.FullName).HasMaxLength(120).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(200);
            entity.Property(c => c.Source).HasMaxLength(40);
            entity.Ignore(c => c.IsAnonymised);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(j => j.Id);
            entity.Property(j => j.Title).HasMaxLength(120).IsRequired();
            entity.Property(j => j.Department).HasMaxLength(60);
            entity.Property(j => j.Location).HasMaxLength(60);
            entity.Ignore(j => j.IsOpen);
        });

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Stage).HasConversion<string>().HasMaxLength(20);
            entity.Property(a => a.FurthestStage).HasConversion<string>().HasMaxLength(20);
            entity.Property(a => a.RejectionReason).HasMaxLength(300);
            entity.HasOne<Candidate>().WithMany().HasForeignKey(a => a.CandidateId);
            entity.HasOne<Job>().WithMany().HasForeignKey(a => a.JobId);
        });

        modelBuilder.Entity<Interview>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Interviewer).HasMaxLength(80);
            entity.Property(i => i.Notes).HasMaxLength(300);
            entity.HasOne<Application>().WithMany().HasForeignKey(i => i.ApplicationId);
        });

        modelBuilder.Entity<Placement>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.AnnualSalary).HasPrecision(12, 2);
            entity.HasOne<Application>().WithMany().HasForeignKey(p => p.ApplicationId);
        });
    }
}
