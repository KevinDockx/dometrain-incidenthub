using IncidentHub.Web.Pages;

namespace IncidentHub.Web.Tests;

public sealed class IndexPageTests
{
    [Fact]
    public async Task OnGetForwardsSeverityAndReturnsIncidents()
    {
        var apiClient = new StubIncidentHubApiClient();
        var page = new IndexModel(apiClient)
        {
            Severity = "Critical"
        };

        await page.OnGetAsync(CancellationToken.None);

        Assert.Equal("Critical", apiClient.Severity);
        Assert.Single(page.Incidents);
    }

    private sealed class StubIncidentHubApiClient : IIncidentHubApiClient
    {
        public string? Severity { get; private set; }

        public Task<IReadOnlyList<IncidentSummary>> GetIncidentsAsync(
            string? severity,
            CancellationToken cancellationToken)
        {
            Severity = severity;
            IReadOnlyList<IncidentSummary> incidents =
            [
                new(
                    1,
                    "Checkout requests are timing out",
                    "Critical",
                    "Investigating",
                    "Maya Chen",
                    DateTimeOffset.Parse("2026-08-20T08:15:00Z"))
            ];
            return Task.FromResult(incidents);
        }

        public Task<IncidentDetails?> GetIncidentAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<int> CreateIncidentAsync(
            CreateIncidentRequest request,
            CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
