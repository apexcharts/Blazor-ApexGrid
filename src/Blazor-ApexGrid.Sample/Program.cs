using Blazor_ApexGrid.Sample;
using Blazor_ApexGrid_Enterprise;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Blazor-ApexGrid-Enterprise: the license key (none in wwwroot/appsettings.json, so the enterprise
// grids render the trial watermark; the key is page-wide, so the community grids apply it too),
// and the feature modules: all of them, unless ApexGrid:Modules names a subset such as
// "Grouping, Aggregation". A community-only app sets the key with builder.Services.AddApexGrid.
builder.Services.AddApexGridEnterprise(options =>
{
    options.LicenseKey = builder.Configuration["ApexGrid:LicenseKey"];
    if (Enum.TryParse<ApexGridEnterpriseModules>(builder.Configuration["ApexGrid:Modules"], out var modules))
        options.Modules = modules;
});

await builder.Build().RunAsync();
