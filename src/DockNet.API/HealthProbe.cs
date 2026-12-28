using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace DockNet.API;

internal static class HealthProbe
{
    // Run inside the shell-free image without starting a second web server.
    public static async Task<int> RunAsync()
    {
        using var client = new HttpClient(new HttpClientHandler
        {
            UseProxy = false,
            AllowAutoRedirect = false
        }) { Timeout = TimeSpan.FromSeconds(3) };

        return await RunAsync(client, Environment.GetEnvironmentVariable("ASPNETCORE_HTTP_PORTS"));
    }

    internal static async Task<int> RunAsync(HttpClient client, string? ports)
    {
        ports ??= "8080";
        if (!ushort.TryParse(ports.Split(';')[0], out var port) || port == 0)
        {
            Console.Error.WriteLine("Expected an HTTP port in ASPNETCORE_HTTP_PORTS.");
            return 1;
        }

        try
        {
            using var response = await client.GetAsync($"http://127.0.0.1:{port}/health");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return 0;
            }

            Console.Error.WriteLine($"Health endpoint returned {(int)response.StatusCode}.");
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            Console.Error.WriteLine(ex.Message);
        }

        return 1;
    }
}
