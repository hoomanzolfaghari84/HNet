using HNet.BlazorApp.Components;
using HNet.BlazorApp.Middleware;
using HNet.BlazorApp.Options;
using HNet.BlazorApp.Services;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.Configure<APISettings>(builder.Configuration.GetSection("APISettings"));

builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<JwtAuthHandler>();

builder.Services.AddHttpClient<AuthService>((sp, client) =>
{
    var apiOptions = sp.GetRequiredService<IOptions<APISettings>>().Value;
    client.BaseAddress = new Uri($"{apiOptions.AuthHostAddress}/api/auth/");
});

// HttpClient that attaches JWT automatically for calling other APIs
builder.Services.AddHttpClient("HNetApi"
//    , (sp, client) =>
//{
//    var apiOptions = sp.GetRequiredService<IOptions<APISettings>>().Value;
//    client.BaseAddress = new Uri(apiOptions.ApiHostAddress); // e.g. https://api.hnet.com/
//}
)
.AddHttpMessageHandler<JwtAuthHandler>();

//builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Trace);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(HNet.BlazorApp.Client._Imports).Assembly);

app.Run();
