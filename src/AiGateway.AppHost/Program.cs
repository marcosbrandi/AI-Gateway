var builder = DistributedApplication.CreateBuilder(args);

const string defaultDevPassword = "aigateway_dev_only_password";

var postgresPassword = builder.AddParameter(
    "postgres-password",
    builder.Configuration["Parameters:postgres-password"] ?? defaultDevPassword);

var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithDataVolume()
    .AddDatabase("ai-gateway");

var api = builder.AddProject<Projects.AiGateway_Api>("api")
    .WithHttpEndpoint(port: 5100, name: "gateway-http")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.AddProject<Projects.AiGateway_Admin>("admin")
    .WithHttpEndpoint(port: 5200, name: "admin-http")
    .WithReference(api)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("AiGateway__ApiBaseUrl", api.GetEndpoint("gateway-http"))
    .WaitFor(api);

builder.Build().Run();
