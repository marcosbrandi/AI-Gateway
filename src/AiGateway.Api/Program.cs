using System.Net.Http.Headers;
using System.Security.Claims;
using AiGateway.Api;
using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Catalog;
using AiGateway.Infrastructure.Execution;
using AiGateway.Infrastructure.Health;
using AiGateway.Infrastructure.Models;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Security;
using AiGateway.Application.Security;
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
using Scalar.AspNetCore;
using System.Net.Http.Json;
using System.Text.Json;

if (args.Length == 1 && args[0] == "--catalog-bootstrap")
{
    Environment.ExitCode = await CatalogBootstrapCommand.RunAsync();
    return;
}

var builder = WebApplication.CreateBuilder(args);

// Development may use a local fallback or .NET User Secrets.
// Staging/Production must receive the master key from a protected environment
// configuration source; never rely on the Development fallback there.
CredentialEncryptionConfiguration.ConfigureForEnvironment(
    builder.Configuration,
    builder.Environment.IsDevelopment());

builder.Services.Configure<ForwardedHeadersOptions>(options =>
    ForwardedHeadersConfiguration.Configure(options, builder.Configuration));

builder.Services.AddCors(options =>
{
    options.AddPolicy("Admin", policy =>
    {
        var adminOrigins = AdminOrigins.GetAll(builder.Configuration);

        if (adminOrigins.Length > 0)
        {
            policy.WithOrigins(adminOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    });
});

var cookieSecurePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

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
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.EventsType = typeof(AdminCookieEvents);
    })
    .AddCookie("External", options =>
    {
        options.Cookie.Name = "ai-gateway-external";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
    });

// External OAuth schemes are only registered when their client credentials are
// fully configured (user secrets or environment). Registering a scheme with an
// empty ClientId makes ASP.NET Core's options validation fail with a 500 on
// every request once authentication middleware resolves the options. The admin
// login endpoints already fail closed for unconfigured providers, so skipping
// registration here matches that contract instead of breaking the whole app.
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    builder.Services.AddAuthentication().AddGoogle("Google", options =>
    {
        options.SignInScheme = "External";
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.CallbackPath = "/admin/auth/external-callback/google";
        options.ClaimActions.MapJsonKey("ai_gateway_email_verified", "email_verified");
    });
}

var githubClientId = builder.Configuration["Authentication:GitHub:ClientId"];
var githubClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"];

if (!string.IsNullOrWhiteSpace(githubClientId) && !string.IsNullOrWhiteSpace(githubClientSecret))
{
    builder.Services.AddAuthentication().AddOAuth("GitHub", options =>
    {
        options.SignInScheme = "External";
        options.ClientId = githubClientId;
        options.ClientSecret = githubClientSecret;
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
            if (context.Identity is null)
                return;

            // The generic OAuth handler does not retrieve the user profile itself.
            // Fetch it explicitly so the configured claim actions can map the
            // stable GitHub user id and display name before identity normalization.
            using var userRequest = new HttpRequestMessage(
                HttpMethod.Get,
                context.Options.UserInformationEndpoint);

            userRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", context.AccessToken);
            userRequest.Headers.UserAgent.ParseAdd("AI-Gateway");

            using var userResponse = await context.Backchannel.SendAsync(
                userRequest,
                context.HttpContext.RequestAborted);

            userResponse.EnsureSuccessStatusCode();

            using var userDocument = await JsonDocument.ParseAsync(
                await userResponse.Content.ReadAsStreamAsync(
                    context.HttpContext.RequestAborted),
                cancellationToken: context.HttpContext.RequestAborted);

            context.RunClaimActions(userDocument.RootElement);

            using var emailRequest = new HttpRequestMessage(
                HttpMethod.Get,
                "https://api.github.com/user/emails");

            emailRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", context.AccessToken);
            emailRequest.Headers.UserAgent.ParseAdd("AI-Gateway");

            using var emailResponse = await context.Backchannel.SendAsync(
                emailRequest,
                context.HttpContext.RequestAborted);

            emailResponse.EnsureSuccessStatusCode();

            var emails = await emailResponse.Content.ReadFromJsonAsync<GitHubEmail[]>(
                context.HttpContext.RequestAborted);

            var email = emails?
                .Where(item => item.Verified)
                .OrderByDescending(item => item.Primary)
                .Select(item => item.Email)
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(email))
            {
                foreach (var existingEmail in context.Identity.FindAll(ClaimTypes.Email).ToArray())
                    context.Identity.RemoveClaim(existingEmail);
                context.Identity.AddClaim(new Claim(ClaimTypes.Email, email));
                context.Identity.AddClaim(new Claim("ai_gateway_email_verified", "true"));
            }
        };
    });
}

builder.Services.AddAiGatewayRateLimiting(builder.Configuration);

builder.Services.AddAuthorizationBuilder()
    // Open registration with approval (owner decision, 2026-12-13): a
    // Pending/Rejected account may sign in and see its status, but every
    // account surface (gateway keys, provider credentials, dashboard,
    // Playground) and the Admin surface require an approved account.
    .AddPolicy("ApprovedAccount", policy =>
        policy.RequireAuthenticatedUser().RequireClaim(
            AiGatewayClaimTypes.AccountApprovalStatus,
            nameof(AiGateway.Domain.Security.AccountApprovalStatus.Approved)))
    .AddPolicy("Admin", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Admin").RequireClaim(
            AiGatewayClaimTypes.AccountApprovalStatus,
            nameof(AiGateway.Domain.Security.AccountApprovalStatus.Approved)));

builder.Services.AddPersistence(builder.Configuration);
// The queue worker is a singleton and retains its registered fetcher. Keep the
// long-lived typed HttpClient safe for DNS changes by recycling pooled
// connections periodically instead of relying on IHttpClientFactory handler
// rotation (which requires creating a new HttpClient instance).
builder.Services.AddHttpClient<IExternalCatalogSourceFetcher, ModelsDevCatalogHttpFetcher>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("AI-Gateway");
})
.ConfigurePrimaryHttpMessageHandler(() =>
    // Fixed HTTPS catalog URL, but redirects are still never followed to an
    // unvalidated target and private/reserved addresses stay blocked.
    ProviderEndpointGuard.CreateHandler(
        ProviderEndpointSecurityOptions.FromConfiguration(builder.Configuration)));
builder.Services.AddHostedService<DatabaseInitializationHostedService>();
builder.Services.AddHostedService<GatewayApiKeyBootstrapper>();
builder.Services.AddSingleton<AdminAuthenticationService>();
builder.Services.AddScoped<IAdminUserIdentityStore, AdminUserIdentityStore>();
builder.Services.AddScoped<IClaimsTransformation, AdminUserClaimsTransformation>();
builder.Services.Configure<AuthGatewayConsumerOptions>(
    builder.Configuration.GetSection(AuthGatewayConsumerOptions.SectionName));
builder.Services.Configure<AdminUserProvisioningOptions>(
    builder.Configuration.GetSection(AdminUserProvisioningOptions.SectionName));
builder.Services.AddScoped<IAdminUserProvisioningService, AdminUserProvisioningService>();
builder.Services.AddScoped<AdminCookieEvents>();
builder.Services.AddExternalAuthenticationProviders();

// AddProviderBootstrap owns the shared provider registry singleton.
builder.Services.AddProviderBootstrap();
builder.Services.AddHostedService<ProviderRegistryHostedService>();

builder.Services.AddProviderDiscovery(builder.Configuration);
builder.Services.AddModelCatalog();
builder.Services.AddOfferCatalog(builder.Configuration);
builder.Services.AddModelDiscovery(builder.Configuration);
builder.Services.AddProviderReadiness();
builder.Services.AddQuotaTracking();
builder.Services.AddProviderHealth();
builder.Services.AddRoutingFoundation();
builder.Services.AddProviderExecution(builder.Configuration);
builder.Services.AddExternalCatalogQueueWorker(builder.Configuration);

// OpenAPI document generation plus the Scalar UI are developer tools: they
// publish the full API surface, including the /internal management routes. Gate
// them to Development, mirroring the dev-login endpoint's environment check.
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOpenApi();
}

var app = builder.Build();

app.UseForwardedHeaders();

// CORS is applied in every environment; the policy only emits headers for the
// explicitly configured Admin origins, so an empty configuration stays same-origin only.
app.UseCors("Admin");

app.UseAuthentication();
app.UseBrowserRequestOriginGuard(builder.Configuration);
app.UseAuthorization();
// After authentication so account/expensive partitions can key on the user.
app.UseRateLimiter();

app.MapHealthEndpoints();

app.MapAdminAuthentication();
app.MapGatewayApiKeyEndpoints();
app.MapUserProviderEndpoints();
app.MapDashboardEndpoints();
app.MapPlaygroundEndpoints();
app.MapPublicApi();
app.MapManagementApi();
app.MapExternalCatalogAdmin();

if (app.Environment.IsDevelopment())
{
    // OpenAPI JSON at /openapi/v1.json, interactive UI at /scalar/v1.
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Run();

public sealed record GitHubEmail(
    string Email,
    bool Primary,
    bool Verified);
