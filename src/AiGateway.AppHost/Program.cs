var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("ai-gateway");

builder.AddProject<Projects.AiGateway_Api>("api")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.AddProject<Projects.AiGateway_Admin>("admin");

builder.Build().Run();
