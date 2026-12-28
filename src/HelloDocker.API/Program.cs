using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

if (args is ["--healthcheck"])
{
    return await HealthProbe.RunAsync();
}

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    message = "Hello from Docker!"
}));

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    timestamp = DateTimeOffset.UtcNow
}));

app.Run();
return 0;
