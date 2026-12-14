namespace IncidentHub.Api.Models;

public sealed class IncidentComment
{
    public int Id { get; set; }
    public int IncidentId { get; set; }
    public required string Author { get; set; }
    public required string Body { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
