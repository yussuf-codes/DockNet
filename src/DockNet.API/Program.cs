using DockNet.API;
using Microsoft.AspNetCore.Builder;

if (args is ["--healthcheck"])
{
    return await HealthProbe.RunAsync();
}

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

app.MapGet("/", Endpoints.Welcome);
app.MapGet("/health", Endpoints.Health);

app.Run();
return 0;
