var builder = DistributedApplication.CreateBuilder(args);

var isRunMode = builder.ExecutionContext.IsRunMode;

IResourceBuilder<IResourceWithConnectionString>? postgres = null;

if (isRunMode)
{
    const string defaultDevPassword = "aigateway_dev_only_password";

    var postgresPassword = builder.AddParameter(
        "postgres-password",
        builder.Configuration["Parameters:postgres-password"] ?? defaultDevPassword);

    postgres = builder.AddPostgres("postgres", password: postgresPassword)
        .WithDataVolume()
        .AddDatabase("ai-gateway");
}

if (!isRunMode)
{
    builder.AddAzureContainerAppEnvironment("aca");
}

var api = builder.AddProject<Projects.AiGateway_Api>("api")
    .WithHttpEndpoint(port: 5100, name: "gateway-http")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health");

if (postgres is not null)
{
    api.WithReference(postgres)
        .WaitFor(postgres);
}
else
{
    var supabaseConnectionString = builder.AddParameter(
        "supabase-connection-string",
        secret: true);

    var gatewayApiKey = builder.AddParameter(
        "gateway-api-key",
        secret: true);

    api.WithEnvironment(
            "ConnectionStrings__ai-gateway",
            supabaseConnectionString)
        .WithEnvironment(
            "AI_GATEWAY_API_KEY",
            gatewayApiKey);
}

if (isRunMode)
{
    builder.AddProject<Projects.AiGateway_Admin>("admin")
        .WithHttpEndpoint(port: 5200, name: "admin-http")
        .WithReference(api)
        .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
        .WithEnvironment("AiGateway__ApiBaseUrl", api.GetEndpoint("gateway-http"))
        .WaitFor(api);
}

builder.Build().Run();
