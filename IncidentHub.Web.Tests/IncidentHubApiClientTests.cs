using System.Net;
using System.Text;

namespace IncidentHub.Web.Tests;

public sealed class IncidentHubApiClientTests
{
    [Fact]
    public async Task GetIncidentsReadsApiResponse()
    {
        using var httpClient = CreateHttpClient(
            HttpStatusCode.OK,
            """
            [
              {
                "id": 1,
                "title": "Checkout requests are timing out",
                "severity": "Critical",
                "status": "Investigating",
                "assignedTo": "Maya Chen",
                "createdAtUtc": "2026-08-20T08:15:00Z"
              }
            ]
            """);
        var client = new IncidentHubApiClient(httpClient);

        var incidents = await client.GetIncidentsAsync(null, CancellationToken.None);

        var incident = Assert.Single(incidents);
        Assert.Equal("Critical", incident.Severity);
    }

    [Fact]
    public async Task GetIncidentsEscapesSeverityFilter()
    {
        var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]", Encoding.UTF8, "application/json")
            });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost")
        };
        var client = new IncidentHubApiClient(httpClient);

        await client.GetIncidentsAsync("Critical&status=Open", CancellationToken.None);

        Assert.Equal(
            "/api/incidents?severity=Critical%26status%3DOpen",
            handler.RequestUri?.PathAndQuery);
    }

    [Fact]
    public async Task GetIncidentReturnsNullForMissingIncident()
    {
        using var httpClient = CreateHttpClient(HttpStatusCode.NotFound, "");
        var client = new IncidentHubApiClient(httpClient);

        var incident = await client.GetIncidentAsync(404, CancellationToken.None);

        Assert.Null(incident);
    }

    [Fact]
    public async Task CreateIncidentReturnsCreatedId()
    {
        using var httpClient = CreateHttpClient(
            HttpStatusCode.Created,
            """
            {
              "id": 42,
              "title": "Search is unavailable",
              "description": "Search requests fail.",
              "severity": "High",
              "status": "Open",
              "assignedTo": null,
              "createdAtUtc": "2026-08-25T10:00:00Z",
              "comments": []
            }
            """);
        var client = new IncidentHubApiClient(httpClient);

        var id = await client.CreateIncidentAsync(
            new CreateIncidentRequest("Search is unavailable", "Search requests fail.", "High", null),
            CancellationToken.None);

        Assert.Equal(42, id);
    }

    private static HttpClient CreateHttpClient(HttpStatusCode statusCode, string body)
    {
        var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });

        return new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost")
        };
    }

    private sealed class StubHttpMessageHandler(HttpResponseMessage response)
        : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            return Task.FromResult(response);
        }
    }
}
