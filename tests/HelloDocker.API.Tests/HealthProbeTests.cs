using System.Net;

namespace HelloDocker.API.Tests;

public class HealthProbeTests
{
    [Theory]
    [InlineData(null, 8080)]
    [InlineData("5001", 5001)]
    [InlineData("9090;8080", 9090)]
    public async Task ProbesLoopbackOnFirstPortOrDefault(string? ports, int expectedPort)
    {
        using var client = new HttpClient(new StubHandler(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal(new Uri($"http://127.0.0.1:{expectedPort}/health"), request.RequestUri);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }));

        Assert.Equal(0, await HealthProbe.RunAsync(client, ports));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("65536")]
    [InlineData("invalid;8080")]
    public async Task InvalidFirstPortFailsWithoutSendingRequest(string ports)
    {
        using var client = new HttpClient(new StubHandler(_ =>
            throw new InvalidOperationException("Unexpected HTTP request")));

        Assert.Equal(1, await HealthProbe.RunAsync(client, ports));
    }

    [Theory]
    [InlineData(HttpStatusCode.NoContent)]
    [InlineData(HttpStatusCode.Redirect)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task RejectsResponsesOtherThanOk(HttpStatusCode status)
    {
        using var client = new HttpClient(new StubHandler(_ => new HttpResponseMessage(status)));

        Assert.Equal(1, await HealthProbe.RunAsync(client, "8080"));
    }

    [Fact]
    public async Task ConnectionFailureReturnsNonzeroExitCode()
    {
        using var client = new HttpClient(new StubHandler(_ => throw new HttpRequestException()));

        Assert.Equal(1, await HealthProbe.RunAsync(client, "8080"));
    }

    [Fact]
    public async Task TimeoutReturnsNonzeroExitCode()
    {
        using var client = new HttpClient(new StubHandler(_ => throw new TaskCanceledException()));

        Assert.Equal(1, await HealthProbe.RunAsync(client, "8080"));
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
