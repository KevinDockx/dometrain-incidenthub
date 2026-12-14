using IncidentHub.Web.Pages;

namespace IncidentHub.Web.Tests;

public sealed class IndexModelTests
{
    [Fact]
    public async Task OnGetForwardsSelectedSeverity()
    {
        var client = new StubApiClient();
        var model = new IndexModel(client) { Severity = "Critical" };
        using var cancellation = new CancellationTokenSource();

        await model.OnGetAsync(cancellation.Token);

        Assert.Equal("Critical", client.Severity);
        Assert.Equal(cancellation.Token, client.CancellationToken);
        Assert.Equal("Critical", model.Severity);
        Assert.Same(client.Incidents, model.Incidents);
    }

    private sealed class StubApiClient : IIncidentHubApiClient
    {
        public string? Severity { get; private set; }
        public CancellationToken CancellationToken { get; private set; }
        public IReadOnlyList<IncidentSummary> Incidents { get; } =
            [new(1, "Incident", "Critical", "Open", null, DateTimeOffset.UtcNow)];

        public Task<IReadOnlyList<IncidentSummary>> GetIncidentsAsync(
            string? severity,
            CancellationToken cancellationToken)
        {
            Severity = severity;
            CancellationToken = cancellationToken;
            return Task.FromResult(Incidents);
        }

        public Task<IncidentDetails?> GetIncidentAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<int> CreateIncidentAsync(CreateIncidentRequest request, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
