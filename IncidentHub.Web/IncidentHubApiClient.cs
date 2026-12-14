using System.Net.Http.Json;

namespace IncidentHub.Web;

public interface IIncidentHubApiClient
{
    Task<IReadOnlyList<IncidentSummary>> GetIncidentsAsync(
        string? severity,
        CancellationToken cancellationToken);
    Task<IncidentDetails?> GetIncidentAsync(int id, CancellationToken cancellationToken);
    Task<int> CreateIncidentAsync(CreateIncidentRequest request, CancellationToken cancellationToken);
}

public sealed class IncidentHubApiClient(HttpClient httpClient) : IIncidentHubApiClient
{
    public async Task<IReadOnlyList<IncidentSummary>> GetIncidentsAsync(
        string? severity,
        CancellationToken cancellationToken)
    {
        var path = string.IsNullOrWhiteSpace(severity)
            ? "api/incidents"
            : $"api/incidents?severity={Uri.EscapeDataString(severity)}";

        return await httpClient.GetFromJsonAsync<List<IncidentSummary>>(
            path,
            cancellationToken) ?? [];
    }

    public async Task<IncidentDetails?> GetIncidentAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync($"api/incidents/{id}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IncidentDetails>(
            cancellationToken: cancellationToken);
    }

    public async Task<int> CreateIncidentAsync(
        CreateIncidentRequest request,
        CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync(
            "api/incidents",
            request,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<IncidentDetails>(
            cancellationToken: cancellationToken);
        return created?.Id ?? throw new InvalidOperationException("The API returned no incident.");
    }
}

public sealed record IncidentSummary(
    int Id,
    string Title,
    string Severity,
    string Status,
    string? AssignedTo,
    DateTimeOffset CreatedAtUtc);

public sealed record IncidentDetails(
    int Id,
    string Title,
    string Description,
    string Severity,
    string Status,
    string? AssignedTo,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<IncidentComment> Comments);

public sealed record IncidentComment(
    int Id,
    string Author,
    string Body,
    DateTimeOffset CreatedAtUtc);

public sealed record CreateIncidentRequest(
    string Title,
    string Description,
    string Severity,
    string? AssignedTo);
