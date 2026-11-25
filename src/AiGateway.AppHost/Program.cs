var builder = DistributedApplication.CreateBuilder(args);

const string defaultDevPassword = "aigateway_dev_only_password";

var postgresPassword = builder.AddParameter(
    "postgres-password",
    builder.Configuration["Parameters:postgres-password"] ?? defaultDevPassword);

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
    builder.Configuration["Parameters:credential-master-key"] ?? "dev-only-master-key-not-for-production");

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

var api = builder.AddDotnetProject(
        "api",
        "../AiGateway.Api/AiGateway.Api.csproj",
        options => options.ExcludeLaunchProfile = true)
    // Aspire starts projects with --no-launch-profile, so a launch profile's
    // ASPNETCORE_ENVIRONMENT never reaches the API (and local runs silently become
    // Production). Propagate the AppHost environment instead: Development locally,
    // the deployment environment when publishing.
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithEnvironment("DOTNET_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithHttpEndpoint(port: 5100, name: "gateway-http")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health/ready", endpointName: "gateway-http")
    // Comma-separated: IConfiguration binds string[] values on ',', not ';'.
    .WithEnvironment("AiGateway__AdminOrigins", "http://localhost:5200,https://localhost:5200")
    .WithEnvironment("AI_GATEWAY_ADMIN_EMAIL", adminEmail)
    .WithEnvironment("AI_GATEWAY_CREDENTIAL_MASTER_KEY", credentialMasterKey)
    .WithReference(postgres)
    .WaitFor(postgres);

builder.AddDotnetProject(
        "admin",
        "../AiGateway.Admin/AiGateway.Admin.csproj",
        options => options.ExcludeLaunchProfile = true)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithHttpEndpoint(port: 5200, name: "admin-http")
    .WaitFor(api);

builder.Build().Run();
