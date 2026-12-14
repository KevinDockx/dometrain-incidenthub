using IncidentHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IncidentHub.Api.Data;

public sealed class IncidentHubDbContext(DbContextOptions<IncidentHubDbContext> options)
    : DbContext(options)
{
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentComment> Comments => Set<IncidentComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Incident>(incident =>
        {
            incident.Property(item => item.Title).HasMaxLength(160);
            incident.Property(item => item.Description).HasMaxLength(4000);
            incident.Property(item => item.AssignedTo).HasMaxLength(120);
            incident.Property(item => item.Severity).HasConversion<string>();
            incident.Property(item => item.Status).HasConversion<string>();
            incident.HasMany(item => item.Comments)
                .WithOne()
                .HasForeignKey(comment => comment.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<IncidentComment>(comment =>
        {
            comment.Property(item => item.Author).HasMaxLength(120);
            comment.Property(item => item.Body).HasMaxLength(2000);
        });
    }
}
