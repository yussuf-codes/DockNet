namespace HelloDocker.API.Tests;

public class EndpointTests
{
    [Fact]
    public void WelcomeReturnsGreeting()
    {
        var result = Endpoints.Welcome();

        Assert.Equal(200, result.StatusCode);
        Assert.Equal("Hello from Docker!", result.Value!.Message);
    }

    [Fact]
    public void HealthReturnsHealthyWithCurrentUtcTimestamp()
    {
        var before = DateTimeOffset.UtcNow;
        var result = Endpoints.Health();
        var after = DateTimeOffset.UtcNow;

        Assert.Equal(200, result.StatusCode);
        Assert.Equal("Healthy", result.Value!.Status);
        Assert.Equal(TimeSpan.Zero, result.Value.Timestamp.Offset);
        Assert.InRange(result.Value.Timestamp, before, after);
    }
}
