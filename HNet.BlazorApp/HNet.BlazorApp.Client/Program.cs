using HNet.BlazorApp.Client.Options;
using HNet.BlazorApp.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

//builder.Services.AddScoped<AuthMessageHandler>();
//builder.Services.AddHttpClient("AuthorizedAPI",options => { }).
//    AddHttpMessageHandler<AuthMessageHandler>();
builder.Services.AddScoped<HttpClient>();

builder.Services.AddSingleton<APISettings>();

await builder.Build().RunAsync();

