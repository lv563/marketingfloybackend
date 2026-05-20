var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.MarketingFloy_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.MarketingFloy_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
