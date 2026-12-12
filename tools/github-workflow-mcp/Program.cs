using System.Net.Http.Headers;
using AiGateway.GitHubWorkflowMcp.Configuration;
using AiGateway.GitHubWorkflowMcp.Services;
using AiGateway.GitHubWorkflowMcp.Tools;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using ModelContextProtocol.AspNetCore;
using ModelContextProtocol.Server;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<GitHubAppOptions>()
    .BindConfiguration(GitHubAppOptions.SectionName)
    .Validate(options => !string.IsNullOrWhiteSpace(options.AppId), "GitHub App ID is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.InstallationId), "GitHub App installation ID is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.PrivateKeyPem), "GitHub App private key is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.Owner), "GitHub repository owner is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.Repository), "GitHub repository name is required.")
    .ValidateOnStart();

builder.Services
    .AddOptions<McpAuthOptions>()
    .BindConfiguration(McpAuthOptions.SectionName)
    .Validate(options => Uri.TryCreate(options.Authority, UriKind.Absolute, out var authority) && authority.Scheme == Uri.UriSchemeHttps,
        "MCP OAuth authority must be an HTTPS URL.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.Audience), "MCP OAuth audience is required.")
    .Validate(options => string.Equals(options.Audience, options.ResourceUri, StringComparison.Ordinal),
        "MCP OAuth audience must exactly match the canonical resource URI.")
    .Validate(options => Uri.TryCreate(options.ResourceUri, UriKind.Absolute, out var resource) && resource.Scheme == Uri.UriSchemeHttps,
        "MCP resource URI must be an HTTPS URL.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.RequiredScope), "MCP OAuth scope is required.")
    .ValidateOnStart();

var authOptions = builder.Configuration.GetSection(McpAuthOptions.SectionName).Get<McpAuthOptions>()
    ?? throw new InvalidOperationException("MCP OAuth configuration is missing.");
if (!Uri.TryCreate(authOptions.ResourceUri, UriKind.Absolute, out var resourceUri)
    || resourceUri.Scheme != Uri.UriSchemeHttps)
{
    throw new InvalidOperationException("MCP OAuth resource URI must be configured as an absolute HTTPS URL.");
}
var resourceMetadataPath = $"/.well-known/oauth-protected-resource{resourceUri.AbsolutePath.TrimEnd('/')}";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authOptions.Authority;
        options.Audience = authOptions.Audience;
        options.RequireHttpsMetadata = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ClockSkew = TimeSpan.FromMinutes(2)
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                var resourceMetadataUri = new Uri(resourceUri.GetLeftPart(UriPartial.Authority) + resourceMetadataPath);
                context.Response.Headers.WWWAuthenticate =
                    $"Bearer resource_metadata=\"{resourceMetadataUri}\", scope=\"{authOptions.RequiredScope}\"";
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("workflow-manage", policy =>
        policy.RequireAuthenticatedUser().RequireAssertion(context =>
            context.User.Claims.Any(claim =>
                (claim.Type == "permissions" && claim.Value == authOptions.RequiredScope)
                || ((claim.Type == "scope" || claim.Type == "scp")
                    && claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        .Contains(authOptions.RequiredScope, StringComparer.Ordinal)))));
});

builder.Services.AddHttpClient("GitHubApi", client =>
{
    client.BaseAddress = new Uri("https://api.github.com/");
    client.DefaultRequestHeaders.UserAgent.ParseAdd("AI-Gateway-Workflow-MCP/1.0");
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
    client.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
});

builder.Services.AddSingleton<GitHubAppTokenProvider>();
builder.Services.AddSingleton<GitHubActionsClient>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options => options.SessionMode = HttpServerSessionMode.Stateless)
    .WithTools<GitHubActionsTools>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/healthz", () => Results.Ok(new { status = "healthy" }));

app.MapGet(resourceMetadataPath, (IOptions<McpAuthOptions> configured) =>
{
    var auth = configured.Value;
    return Results.Json(new
    {
        resource = auth.ResourceUri,
        authorization_servers = new[] { auth.Authority },
        scopes_supported = new[] { auth.RequiredScope },
        bearer_methods_supported = new[] { "header" },
    });
});

app.MapMcp("/mcp").RequireAuthorization("workflow-manage");
app.Run();

public partial class Program { }
