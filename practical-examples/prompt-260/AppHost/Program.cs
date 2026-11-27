var builder = DistributedApplication.CreateBuilder(args);
var backend = builder.AddProject<Projects.Backend>("backend").WithHttpEndpoint(name: "http");
builder.AddProject<Projects.Example>("workshop-web").WithReference(backend).WithEnvironment("Backend__Url", backend.GetEndpoint("http")).WaitFor(backend).WithHttpHealthCheck("/health");
builder.Build().Run();
