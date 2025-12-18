var builder = DistributedApplication.CreateBuilder(args);

var server = builder.AddProject<Projects.aspire_ts_cs_Server>("server")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

#pragma warning disable ASPIRECERTIFICATES001
var webfrontend = builder.AddViteApp("webfrontend", "../frontend")
    .WithReference(server)
    .WithHttpsDeveloperCertificate()
    .WaitFor(server);
server.PublishWithContainerFiles(webfrontend, "./wwwroot");

builder.Build().Run();
