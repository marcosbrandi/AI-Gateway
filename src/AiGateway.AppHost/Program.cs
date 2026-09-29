var builder = DistributedApplication.CreateBuilder(args);

// Pin the Postgres credentials. WithDataVolume() persists the cluster across runs, but
// Aspire otherwise generates a random password each start, which no longer matches the
// existing data directory and makes the health check fail forever.
//
// This value is for LOCAL DEVELOPMENT ONLY. Do not reuse it outside a dev machine: set
// Parameters__postgres-password via user secrets or an environment variable in any
// shared or deployed environment.
const string DefaultDevPassword = "aigateway_dev_only_password";

var postgresPassword = builder.AddParameter(
    "postgres-password",
    builder.Configuration["Parameters:postgres-password"] ?? DefaultDevPassword);

var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithDataVolume()
    .AddDatabase("ai-gateway");

var api = builder.AddProject<Projects.AiGateway_Api>("api")
    .WithHttpEndpoint(port: 5100, name: "gateway-http")
    .WithReference(postgres)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WaitFor(postgres);

builder.AddProject<Projects.AiGateway_Admin>("admin")
    .WithHttpEndpoint(port: 5200, name: "admin-http")
    .WithReference(api)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("AiGateway__ApiBaseUrl", api.GetEndpoint("gateway-http"))
    .WaitFor(api);

builder.Build().Run();
