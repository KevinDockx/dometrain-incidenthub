using IncidentHub.Api.Models;

namespace IncidentHub.Api.Tests;

public sealed class CreateIncidentRequestTests
{
    [Fact]
    public void ValidateRequiresDescription()
    {
        var request = new CreateIncidentRequest(
            "Payment failure",
            " ",
            IncidentSeverity.Critical,
            null);

        var errors = request.Validate();

        Assert.Contains("description", errors.Keys);
    }
}
