using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DockNet.API;

internal sealed record WelcomeResponse(string Message);
internal sealed record HealthResponse(string Status, DateTimeOffset Timestamp);

internal static class Endpoints
{
    public static Ok<WelcomeResponse> Welcome() =>
        TypedResults.Ok(new WelcomeResponse("Hello from DockNet!"));

    public static Ok<HealthResponse> Health() =>
        TypedResults.Ok(new HealthResponse("Healthy", DateTimeOffset.UtcNow));
}
