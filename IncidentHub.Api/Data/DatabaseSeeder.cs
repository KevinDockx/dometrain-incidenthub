using IncidentHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IncidentHub.Api.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IncidentHubDbContext db,
        CancellationToken cancellationToken = default)
    {
        if (await db.Incidents.AnyAsync(cancellationToken))
        {
            return;
        }

        db.Incidents.AddRange(
            new Incident
            {
                Title = "Checkout requests are timing out",
                Description = "Customers in the EU region report intermittent timeouts during checkout.",
                Severity = IncidentSeverity.Critical,
                Status = IncidentStatus.Investigating,
                AssignedTo = "Maya Chen",
                CreatedAtUtc = DateTimeOffset.Parse("2026-08-20T08:15:00Z"),
                Comments =
                [
                    new IncidentComment
                    {
                        Author = "Maya Chen",
                        Body = "The failures line up with a database connection spike.",
                        CreatedAtUtc = DateTimeOffset.Parse("2026-08-20T08:32:00Z")
                    }
                ]
            },
            new Incident
            {
                Title = "Delayed order confirmation emails",
                Description = "Confirmation emails are arriving between ten and twenty minutes late.",
                Severity = IncidentSeverity.Medium,
                Status = IncidentStatus.Open,
                AssignedTo = null,
                CreatedAtUtc = DateTimeOffset.Parse("2026-08-19T14:40:00Z")
            },
            new Incident
            {
                Title = "Admin dashboard export uses stale data",
                Description = "The CSV export can omit updates made during the previous hour.",
                Severity = IncidentSeverity.High,
                Status = IncidentStatus.Open,
                AssignedTo = "Jordan Lee",
                CreatedAtUtc = DateTimeOffset.Parse("2026-08-18T11:05:00Z")
            },
            new Incident
            {
                Title = "Typo on account settings page",
                Description = "The notification preference helper text contains a spelling mistake.",
                Severity = IncidentSeverity.Low,
                Status = IncidentStatus.Resolved,
                AssignedTo = "Avery Singh",
                CreatedAtUtc = DateTimeOffset.Parse("2026-08-17T09:20:00Z")
            });

        await db.SaveChangesAsync(cancellationToken);
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IncidentHubDbContext>();
        await db.Database.MigrateAsync();
        await SeedAsync(db);
    }
}
