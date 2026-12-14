using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IncidentHub.Web.Pages.Incidents;

public sealed class CreateModel(IIncidentHubApiClient apiClient) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var id = await apiClient.CreateIncidentAsync(
            new CreateIncidentRequest(
                Input.Title,
                Input.Description,
                Input.Severity,
                Input.AssignedTo),
            cancellationToken);

        return RedirectToPage("/Incidents/Details", new { id });
    }

    public sealed class InputModel
    {
        [Required, StringLength(160)]
        public string Title { get; set; } = "";

        [Required, StringLength(4000)]
        public string Description { get; set; } = "";

        [Required]
        public string Severity { get; set; } = "Medium";

        [StringLength(120)]
        public string? AssignedTo { get; set; }
    }
}
