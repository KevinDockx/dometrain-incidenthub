namespace IncidentHub.Api.Models;

public sealed record IncidentSummary(
    int Id,
    string Title,
    string Severity,
    string Status,
    string? AssignedTo,
    DateTimeOffset CreatedAtUtc)
{
    public static IncidentSummary FromEntity(Incident incident) =>
        new(
            incident.Id,
            incident.Title,
            incident.Severity.ToString(),
            incident.Status.ToString(),
            incident.AssignedTo,
            incident.CreatedAtUtc);
}

public sealed record IncidentDetails(
    int Id,
    string Title,
    string Description,
    string Severity,
    string Status,
    string? AssignedTo,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<CommentResponse> Comments)
{
    public static IncidentDetails FromEntity(Incident incident) =>
        new(
            incident.Id,
            incident.Title,
            incident.Description,
            incident.Severity.ToString(),
            incident.Status.ToString(),
            incident.AssignedTo,
            incident.CreatedAtUtc,
            incident.Comments
                .OrderBy(comment => comment.CreatedAtUtc)
                .Select(CommentResponse.FromEntity)
                .ToList());
}

public sealed record CommentResponse(
    int Id,
    string Author,
    string Body,
    DateTimeOffset CreatedAtUtc)
{
    public static CommentResponse FromEntity(IncidentComment comment) =>
        new(comment.Id, comment.Author, comment.Body, comment.CreatedAtUtc);
}

public sealed record CreateIncidentRequest(
    string Title,
    string Description,
    IncidentSeverity Severity,
    string? AssignedTo)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(Title))
        {
            errors["title"] = ["Title is required."];
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            errors["description"] = ["Description is required."];
        }

        return errors;
    }
}

public sealed record AddCommentRequest(string Author, string Body);
public sealed record AssignIncidentRequest(string? AssignedTo);
public sealed record UpdateStatusRequest(IncidentStatus Status);
public sealed record IncidentMetadata(IReadOnlyList<string> Severities, IReadOnlyList<string> Statuses);
