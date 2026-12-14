using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IncidentHub.Web.Pages.Incidents;

public sealed class DetailsModel(IIncidentHubApiClient apiClient) : PageModel
{
    public IncidentDetails Incident { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var incident = await apiClient.GetIncidentAsync(id, cancellationToken);
        if (incident is null)
        {
            return NotFound();
        }

        Incident = incident;
        return Page();
    }
}
