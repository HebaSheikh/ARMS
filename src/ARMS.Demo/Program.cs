using ARMS.Core;
using ARMS.Demo;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// There is no server in this demo: the same C# services the API uses are compiled to
// WebAssembly and run in the browser tab, on the invented sample agency.
builder.Services.AddSingleton<IReadOnlyList<Job>>(_ => SampleAgency.Jobs());
builder.Services.AddSingleton<IReadOnlyList<Candidate>>(_ => SampleAgency.Candidates());
builder.Services.AddSingleton<IReadOnlyList<Application>>(_ => SampleAgency.Applications());
builder.Services.AddSingleton<IReadOnlyList<Interview>>(_ => SampleAgency.Interviews());
builder.Services.AddSingleton<IReadOnlyList<Placement>>(_ => SampleAgency.Placements());
builder.Services.AddSingleton<FunnelService>();
builder.Services.AddSingleton<TimeToFillService>();
builder.Services.AddSingleton<RetentionService>();
builder.Services.AddSingleton<ScoringService>();
builder.Services.AddSingleton<FeeService>();
builder.Services.AddSingleton<DashboardService>();

await builder.Build().RunAsync();
