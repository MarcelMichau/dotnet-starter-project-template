using DotNetStarterProjectTemplate.Application.Shared;

var builder = DistributedApplication.CreateBuilder(args);

// Pin the multi-architecture Azure SQL Database image for local runs on x64 and ARM64.
var database = builder.AddAzureSqlServer("sql-server")
    .RunAsContainer(container => container
        .WithImageRegistry("mcr.microsoft.com")
        .WithImage("mssql/azure-sql-db-server", "latest")
        .WithImageSHA256("a3591ad6a6b0e47e768de141cd211c0bef2bf0b739cec0ff21b777894d6b411a"))
    .AddDatabase("database");

var worker = builder.AddDotnetProject($"{Constants.AppAbbreviation}-worker", "../DotNetStarterProjectTemplate.Worker/DotNetStarterProjectTemplate.Worker.csproj")
    .WithReference(database)
    .WaitFor(database);

builder.AddDotnetProject($"{Constants.AppAbbreviation}-api", "../DotNetStarterProjectTemplate.Api/DotNetStarterProjectTemplate.Api.csproj")
    .WithReference(database)
    .WaitFor(worker)
    .WithHttpHealthCheck("health")
    .WithHttpHealthCheck("alive")
    .WithExternalHttpEndpoints();

builder.Build().Run();
