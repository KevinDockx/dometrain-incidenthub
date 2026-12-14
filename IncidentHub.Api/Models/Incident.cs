namespace IncidentHub.Api.Models;

public sealed class Incident
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public IncidentSeverity Severity { get; set; }
    public IncidentStatus Status { get; set; }
    public string? AssignedTo { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public List<IncidentComment> Comments { get; set; } = [];
}

public enum IncidentSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public enum IncidentStatus
{
    Open,
    Investigating,
    Resolved
}
