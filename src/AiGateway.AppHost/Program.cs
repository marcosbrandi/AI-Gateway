var builder = DistributedApplication.CreateBuilder(args);
var isDevelopment = string.Equals(
    builder.Environment.EnvironmentName,
    "Development",
    StringComparison.OrdinalIgnoreCase);

const string defaultDevPassword = "aigateway_dev_only_password";

var postgresPassword = builder.AddParameter(
    "postgres-password",
    builder.Configuration["Parameters:postgres-password"] ?? defaultDevPassword,
    secret: true);

// Admin sign-in credentials. Bootstrap external login requires AI_GATEWAY_ADMIN_EMAIL
// to match the signing-in account AND an empty AdminUsers table. Google/GitHub OAuth
// client secrets are supplied by the developer (user secrets or environment) and are
// deliberately NOT defaulted here, so an unconfigured local run fails closed instead of
// attempting a login that cannot succeed.
var adminEmail = builder.AddParameter(
    "admin-email",
    builder.Configuration["Parameters:admin-email"] ?? "admin@example.com");

var credentialMasterKey = builder.AddParameter(
    "credential-master-key",
    builder.Configuration["AI_GATEWAY_CREDENTIAL_MASTER_KEY"] ??
    builder.Configuration["CredentialEncryption:MasterKey"] ??
    builder.Configuration["Parameters:credential-master-key"] ??
    "dev-only-master-key-not-for-production",
    secret: true);

var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    // Keep local and production on the same explicitly pinned PostgreSQL patch release.
    .WithImageTag("18.7")
    // Explicit, workspace-owned volume. Keeps data persistent across runs; the
    // container itself is still session-scoped. Do not rename casually: the volume
    // is initialized with the postgres-password parameter on first boot, and a
    // mismatch between the stored password and this parameter breaks authentication
    // for every resource connecting to this database.
    .WithDataVolume("aigateway-postgres-data")
    .AddDatabase("ai-gateway");

// Build both application workloads from the same Dockerfiles used by the production
// images. The repository root is the build context because the Dockerfiles copy the
// solution, central package versions, seed data and deployment configuration.
var api = builder.AddDockerfile("api", "../..", "deploy/api/Dockerfile")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithEnvironment("DOTNET_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithHttpEndpoint(port: 5100, targetPort: 8080, name: "gateway-http")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health/ready", endpointName: "gateway-http")
    // Comma-separated: IConfiguration binds string[] values on ',', not ';'.
    .WithEnvironment("AiGateway__AdminOrigins", "http://localhost:5200,https://localhost:5200")
    .WithEnvironment("AiGateway__AdminOrigin", "http://localhost:5200")
    .WithEnvironment("AI_GATEWAY_ADMIN_EMAIL", adminEmail)
    .WithEnvironment("AI_GATEWAY_ADMIN_BYPASS_EMAIL", adminEmail)
    .WithEnvironment("AI_GATEWAY_CREDENTIAL_MASTER_KEY", credentialMasterKey)
    .WithReference(postgres)
    .WaitFor(postgres);

// AppHost and API intentionally share the API project's UserSecretsId. Forward
// locally configured OAuth credentials into the API container as secret parameters;
// no OAuth value is copied into appsettings or a committed Docker build argument.
if (isDevelopment)
{
    var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
    var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    if (!string.IsNullOrWhiteSpace(googleClientId))
        api.WithEnvironment("Authentication__Google__ClientId", googleClientId);
    if (!string.IsNullOrWhiteSpace(googleClientSecret))
    {
        var secret = builder.AddParameter("google-client-secret", googleClientSecret, secret: true);
        api.WithEnvironment("Authentication__Google__ClientSecret", secret);
    }

    var githubClientId = builder.Configuration["Authentication:GitHub:ClientId"];
    var githubClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"];
    if (!string.IsNullOrWhiteSpace(githubClientId))
        api.WithEnvironment("Authentication__GitHub__ClientId", githubClientId);
    if (!string.IsNullOrWhiteSpace(githubClientSecret))
    {
        var secret = builder.AddParameter("github-client-secret", githubClientSecret, secret: true);
        api.WithEnvironment("Authentication__GitHub__ClientSecret", secret);
    }
}

var admin = builder.AddDockerfile("admin", "../..", "deploy/web/Dockerfile")
    .WithHttpEndpoint(port: 5200, targetPort: 80, name: "admin-http")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/", endpointName: "admin-http")
    // The browser client is static content served by Nginx. Keep its development
    // sign-in affordance explicit and disabled in every non-Development AppHost run.
    .WithEnvironment(
        "AI_GATEWAY_DEVELOPMENT_AUTH_ENABLED",
        builder.Environment.IsDevelopment() ? "true" : "false")
    .WaitFor(api);

builder.Build().Run();
