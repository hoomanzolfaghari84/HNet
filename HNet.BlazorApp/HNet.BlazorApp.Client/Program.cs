using HNet.BlazorApp.Client.Options;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
//using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

//builder.Services.AddScoped<HttpClient>();

//builder.Services.AddSingleton<APISettings>();

await builder.Build().RunAsync();

