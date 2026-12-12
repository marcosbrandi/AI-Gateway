using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using AiGateway.GitHubWorkflowMcp.Configuration;
using AiGateway.GitHubWorkflowMcp.Services;
using AiGateway.GitHubWorkflowMcp.Tools;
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
    .Validate(options => options.BearerToken.Length >= 32, "MCP bearer token must contain at least 32 characters.")
    .ValidateOnStart();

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
var authOptions = app.Services.GetRequiredService<IOptions<McpAuthOptions>>().Value;
var expectedToken = Encoding.UTF8.GetBytes(authOptions.BearerToken);

app.Use(async (context, next) =>
{
    if (string.Equals(context.Request.Path.Value, "/healthz", StringComparison.OrdinalIgnoreCase))
    {
        await next(context);
        return;
    }

    if (!context.Request.Path.StartsWithSegments("/mcp"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    if (!AuthenticationHeaderValue.TryParse(context.Request.Headers.Authorization, out var authorization)
        || !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
        || string.IsNullOrEmpty(authorization.Parameter))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    var suppliedToken = Encoding.UTF8.GetBytes(authorization.Parameter);
    if (suppliedToken.Length != expectedToken.Length
        || !CryptographicOperations.FixedTimeEquals(suppliedToken, expectedToken))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    await next(context);
});

app.MapGet("/healthz", () => Results.Ok(new { status = "healthy" }));
app.MapMcp("/mcp");
app.Run();

public partial class Program { }
