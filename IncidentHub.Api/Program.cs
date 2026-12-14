using IncidentHub.Api.Data;
using IncidentHub.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddDbContext<IncidentHubDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("IncidentHub")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await app.Services.InitializeDatabaseAsync();

var incidents = app.MapGroup("/api/incidents");

incidents.MapGet("/", async (IncidentSeverity? severity, IncidentHubDbContext db, CancellationToken cancellationToken) =>
{
    var query = db.Incidents.AsNoTracking();

    if (severity is not null)
    {
        query = query.Where(incident => incident.Severity == severity);
    }

    var items = await query
        .Select(incident => IncidentSummary.FromEntity(incident))
        .ToListAsync(cancellationToken);

    return Results.Ok(items.OrderByDescending(incident => incident.CreatedAtUtc));
});

incidents.MapGet("/{id:int}", async (int id, IncidentHubDbContext db, CancellationToken cancellationToken) =>
{
    var incident = await db.Incidents
        .AsNoTracking()
        .Include(item => item.Comments)
        .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    return incident is null
        ? Results.NotFound()
        : Results.Ok(IncidentDetails.FromEntity(incident));
});

incidents.MapPost("/", async (CreateIncidentRequest request, IncidentHubDbContext db, CancellationToken cancellationToken) =>
{
    var errors = request.Validate();
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var incident = new Incident
    {
        Title = request.Title.Trim(),
        Description = request.Description.Trim(),
        Severity = request.Severity,
        Status = IncidentStatus.Open,
        AssignedTo = string.IsNullOrWhiteSpace(request.AssignedTo) ? null : request.AssignedTo.Trim(),
        CreatedAtUtc = DateTimeOffset.UtcNow
    };

    db.Incidents.Add(incident);
    await db.SaveChangesAsync(cancellationToken);

    return Results.Created($"/api/incidents/{incident.Id}", IncidentDetails.FromEntity(incident));
});

incidents.MapPost("/{id:int}/comments", async (
    int id,
    AddCommentRequest request,
    IncidentHubDbContext db,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Author) || string.IsNullOrWhiteSpace(request.Body))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["comment"] = ["Author and body are required."]
        });
    }

    var incident = await db.Incidents.FindAsync([id], cancellationToken);
    if (incident is null)
    {
        return Results.NotFound();
    }

    var comment = new IncidentComment
    {
        IncidentId = id,
        Author = request.Author.Trim(),
        Body = request.Body.Trim(),
        CreatedAtUtc = DateTimeOffset.UtcNow
    };

    db.Comments.Add(comment);
    await db.SaveChangesAsync(cancellationToken);
    return Results.Created($"/api/incidents/{id}", CommentResponse.FromEntity(comment));
});

incidents.MapPatch("/{id:int}/assignment", async (
    int id,
    AssignIncidentRequest request,
    IncidentHubDbContext db,
    CancellationToken cancellationToken) =>
{
    var incident = await db.Incidents.FindAsync([id], cancellationToken);
    if (incident is null)
    {
        return Results.NotFound();
    }

    incident.AssignedTo = string.IsNullOrWhiteSpace(request.AssignedTo) ? null : request.AssignedTo.Trim();
    await db.SaveChangesAsync(cancellationToken);
    return Results.NoContent();
});

incidents.MapPatch("/{id:int}/status", async (
    int id,
    UpdateStatusRequest request,
    IncidentHubDbContext db,
    CancellationToken cancellationToken) =>
{
    var incident = await db.Incidents.FindAsync([id], cancellationToken);
    if (incident is null)
    {
        return Results.NotFound();
    }

    incident.Status = request.Status;
    await db.SaveChangesAsync(cancellationToken);
    return Results.NoContent();
});

app.MapGet("/api/metadata", () => Results.Ok(new IncidentMetadata(
    Enum.GetNames<IncidentSeverity>(),
    Enum.GetNames<IncidentStatus>())));

if (app.Environment.IsDevelopment())
{
    app.MapPost("/api/development/reset", async (IncidentHubDbContext db, CancellationToken cancellationToken) =>
    {
        await db.Database.EnsureDeletedAsync(cancellationToken);
        await db.Database.MigrateAsync(cancellationToken);
        await DatabaseSeeder.SeedAsync(db, cancellationToken);
        return Results.NoContent();
    });
}

app.Run();

public partial class Program;
