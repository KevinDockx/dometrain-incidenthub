using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IncidentHub.Web.Pages;

public class IndexModel(IIncidentHubApiClient apiClient) : PageModel
{
    public IReadOnlyList<IncidentSummary> Incidents { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? Severity { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Incidents = await apiClient.GetIncidentsAsync(Severity, cancellationToken);
    }
}
