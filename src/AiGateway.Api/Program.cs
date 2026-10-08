using System.Net.Http.Headers;
using System.Security.Claims;
using AiGateway.Api;
using AiGateway.Infrastructure.Execution;
using AiGateway.Infrastructure.Health;
using AiGateway.Infrastructure.Models;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using AiGateway.Infrastructure.Providers;
using AiGateway.Infrastructure.Quota;
using AiGateway.Infrastructure.Routing;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsProduction())
    CredentialEncryptionConfiguration.ValidateForProduction(builder.Configuration);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost |
        ForwardedHeaders.XForwardedPrefix;

    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Admin", policy =>
    {
        var adminOrigin = builder.Configuration["AiGateway:AdminOrigin"];

        if (!string.IsNullOrWhiteSpace(adminOrigin))
        {
            policy.WithOrigins(adminOrigin)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    });
});

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = AdminAuthenticationEndpoints.CookieScheme;
        options.DefaultSignInScheme = AdminAuthenticationEndpoints.CookieScheme;
        options.DefaultChallengeScheme = AdminAuthenticationEndpoints.CookieScheme;
    })
    .AddCookie(AdminAuthenticationEndpoints.CookieScheme, options =>
    {
        options.Cookie.Name = "ai-gateway-admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.EventsType = typeof(AdminCookieEvents);
    })
    .AddCookie("External", options =>
    {
        options.Cookie.Name = "ai-gateway-external";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
    })
    .AddGoogle("Google", options =>
    {
        options.SignInScheme = "External";
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? string.Empty;
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? string.Empty;
        options.CallbackPath = "/admin/auth/external-callback/google";
    })
    .AddOAuth("GitHub", options =>
    {
        options.SignInScheme = "External";
        options.ClientId = builder.Configuration["Authentication:GitHub:ClientId"] ?? string.Empty;
        options.ClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"] ?? string.Empty;
        options.AuthorizationEndpoint = "https://github.com/login/oauth/authorize";
        options.TokenEndpoint = "https://github.com/login/oauth/access_token";
        options.UserInformationEndpoint = "https://api.github.com/user";
        options.CallbackPath = "/admin/auth/external-callback/github";
        options.Scope.Add("read:user");
        options.Scope.Add("user:email");
        options.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "id");
        options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
        options.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
        options.Events.OnCreatingTicket = async context =>
        {
            if (context.Identity is null ||
                !string.IsNullOrWhiteSpace(context.Identity.FindFirst(ClaimTypes.Email)?.Value))
                return;

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "https://api.github.com/user/emails");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", context.AccessToken);
            request.Headers.UserAgent.ParseAdd("AI-Gateway");

            using var response = await context.Backchannel.SendAsync(
                request,
                context.HttpContext.RequestAborted);

            response.EnsureSuccessStatusCode();

            var emails = await response.Content.ReadFromJsonAsync<GitHubEmail[]>(
                context.HttpContext.RequestAborted);

            var email = emails?
                .Where(item => item.Verified)
                .OrderByDescending(item => item.Primary)
                .Select(item => item.Email)
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(email))
                context.Identity.AddClaim(new Claim(ClaimTypes.Email, email));
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Admin", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Admin"));

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddHostedService<DatabaseInitializationHostedService>();
builder.Services.AddHostedService<GatewayApiKeyBootstrapper>();
builder.Services.AddSingleton<AdminAuthenticationService>();
builder.Services.AddScoped<AdminCookieEvents>();
builder.Services.AddExternalAuthenticationProviders();

// AddProviderBootstrap owns the shared provider registry singleton.
builder.Services.AddProviderBootstrap();
builder.Services.AddHostedService<ProviderRegistryHostedService>();

builder.Services.AddProviderDiscovery();
builder.Services.AddModelCatalog();
builder.Services.AddOfferCatalog(builder.Configuration);
builder.Services.AddModelDiscovery(builder.Configuration);
builder.Services.AddProviderReadiness();
builder.Services.AddQuotaTracking();
builder.Services.AddProviderHealth();
builder.Services.AddRoutingFoundation();
builder.Services.AddProviderExecution();

var app = builder.Build();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
    app.UseCors("Admin");

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .AllowAnonymous();

app.MapAdminAuthentication();
app.MapPublicApi();
app.MapManagementApi();

app.Run();

public sealed record GitHubEmail(
    string Email,
    bool Primary,
    bool Verified);
