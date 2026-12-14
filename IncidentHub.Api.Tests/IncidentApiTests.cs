using System.Net;
using System.Net.Http.Json;
using IncidentHub.Api.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace IncidentHub.Api.Tests;

public sealed class IncidentApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client;

    public IncidentApiTests(WebApplicationFactory<Program> factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task GetIncidentsReturnsStableSeedData()
    {
        await client.PostAsync("/api/development/reset", content: null);

        var incidents = await client.GetFromJsonAsync<List<IncidentSummary>>("/api/incidents");

        Assert.NotNull(incidents);
        Assert.Equal(4, incidents.Count);
        Assert.Contains(incidents, incident => incident.Title == "Checkout requests are timing out");
        Assert.Equal(
            incidents.OrderByDescending(incident => incident.CreatedAtUtc).Select(incident => incident.Id),
            incidents.Select(incident => incident.Id));
    }

    [Fact]
    public async Task GetIncidentsFiltersBySeverity()
    {
        await client.PostAsync("/api/development/reset", content: null);

        var incidents = await client.GetFromJsonAsync<List<IncidentSummary>>("/api/incidents?severity=Critical");

        Assert.NotNull(incidents);
        var incident = Assert.Single(incidents);
        Assert.Equal(nameof(IncidentSeverity.Critical), incident.Severity);
    }

    [Fact]
    public async Task GetIncidentIncludesComments()
    {
        await client.PostAsync("/api/development/reset", content: null);

        var incident = await client.GetFromJsonAsync<IncidentDetails>("/api/incidents/1");

        Assert.NotNull(incident);
        Assert.Single(incident.Comments);
        Assert.Equal("Maya Chen", incident.Comments[0].Author);
    }

    [Fact]
    public async Task CreateIncidentRejectsMissingTitle()
    {
        var request = new CreateIncidentRequest(
            "",
            "A useful description",
            IncidentSeverity.High,
            null);

        var response = await client.PostAsJsonAsync("/api/incidents", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
