using Microsoft.Extensions.Configuration;
using Microsoft.PowerPlatform.Dataverse.Client;
using Polly;
using Polly.Retry;

namespace Bofor.D365.ApiTests.Helpers;

public static class DataverseClientFactory
{
    /// <summary>
    /// Polly retry policy for Dataverse API throttling (HTTP 429).
    /// Uses exponential backoff: 2s, 4s, 8s.
    /// </summary>
    public static readonly AsyncRetryPolicy RetryPolicy =
        Policy
            .Handle<Exception>(ex =>
                ex.Message.Contains("429") ||
                ex.Message.Contains("throttled", StringComparison.OrdinalIgnoreCase))
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (ex, wait, attempt, _) =>
                    Console.WriteLine($"[Throttled] Retry {attempt} after {wait.TotalSeconds}s: {ex.Message}"));

    public static ServiceClient Create(IConfiguration config)
    {
        var url          = config["Dataverse:Url"]          ?? throw new InvalidOperationException("Dataverse:Url not configured");
        var tenantId     = config["Dataverse:TenantId"]     ?? throw new InvalidOperationException("Dataverse:TenantId not configured");
        var clientId     = config["Dataverse:ClientId"]     ?? throw new InvalidOperationException("Dataverse:ClientId not configured");
        var clientSecret = config["Dataverse:ClientSecret"] ?? throw new InvalidOperationException("Dataverse:ClientSecret not configured");

        var connectionString =
            $"AuthType=ClientSecret;" +
            $"Url={url};" +
            $"TenantId={tenantId};" +
            $"ClientId={clientId};" +
            $"ClientSecret={clientSecret};" +
            $"RequireNewInstance=true;";

        return new ServiceClient(connectionString);
    }
}
