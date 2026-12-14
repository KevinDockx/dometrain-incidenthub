using IncidentHub.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpClient<IIncidentHubApiClient, IncidentHubApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["IncidentHubApi:BaseUrl"]
        ?? throw new InvalidOperationException("IncidentHubApi:BaseUrl is required."));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

public partial class Program;
