using AiGateway.Admin;
using AiGateway.Admin.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");

var apiBaseUrl = builder.Configuration["AiGateway:ApiBaseUrl"];

if (string.IsNullOrWhiteSpace(apiBaseUrl))
    throw new InvalidOperationException("AiGateway:ApiBaseUrl is not configured.");

builder.Services.AddTransient<CookieHandler>();

builder.Services.AddHttpClient("AiGateway", client =>
    client.BaseAddress = new Uri(apiBaseUrl, UriKind.Absolute))
    .AddHttpMessageHandler<CookieHandler>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("AiGateway"));

builder.Services.AddScoped<IAiGatewayAdminClient, AiGatewayAdminClient>();
builder.Services.AddScoped<AdminSession>();

builder.Services.AddMudServices();

await builder.Build().RunAsync();
