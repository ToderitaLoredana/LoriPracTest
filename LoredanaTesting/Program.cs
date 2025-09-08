using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using LoredanaTesting;
using LoredanaTesting.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API in Docker:
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri("http://localhost:5199/") });
builder.Services.AddScoped<ApiNotesService>();

await builder.Build().RunAsync();