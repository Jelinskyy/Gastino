using Gastino.Client;
using Gastino.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5030/") // wpisz port swojego Gastino.Server
});

builder.Services.AddScoped<IGasStationService, ApiGasStationService>();
builder.Services.AddScoped<GoogleMapsJsInterop>();

await builder.Build().RunAsync();