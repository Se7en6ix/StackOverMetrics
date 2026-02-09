using Microsoft.EntityFrameworkCore;
using StackOverMetrics.Domain.Entities;

namespace StackOverMetrics.Infrastructure.Persistence.Data;

public class StackOverMetricsDbContext(DbContextOptions<StackOverMetricsDbContext> options)
    : DbContext(options)
{
    public DbSet<Question> Questions { get; set; } = default!;
    public DbSet<Owner> Owners { get; set; } = default!;
    public DbSet<QuestionMetric> QuestionMetrics { get; set; } = default!;
    public DbSet<QuestionMetricDetail> QuestionMetricDetails { get; set; } = default!;
    public DbSet<OwnerMetric> OwnerMetrics { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Question>()
                    .Property(p => p.QuestionId)
                    .ValueGeneratedNever();

        // ===================== QuestionMetric =====================
        modelBuilder.Entity<QuestionMetric>(entity =>
        {
            // 1-to-many: QuestionMetric -> QuestionMetricDetail
            entity.HasMany(qm => qm.Details)
                  .WithOne(d => d.QuestionMetric)
                  .HasForeignKey(d => d.QuestionMetricId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Unique index on CalculatedAt per batch
            entity.HasIndex(qm => qm.CalculatedAt).IsUnique();
        });

        // ===================== QuestionMetricDetail =====================
        modelBuilder.Entity<QuestionMetricDetail>(entity =>
        {
            // Unique per batch + question
            entity.HasIndex(d => new { d.QuestionMetricId, d.QuestionId }).IsUnique();

            // FK to Question
            entity.HasOne(d => d.Question)
                  .WithMany()  // no collection on Question
                  .HasForeignKey(d => d.QuestionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<OwnerMetric>().HasIndex(p => new { p.UserId }).IsUnique();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.EnableSensitiveDataLogging();
    }
}
