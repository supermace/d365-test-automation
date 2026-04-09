namespace Bofor.D365.ApiTests.Helpers;

/// <summary>
/// Polling helper for async Dataverse operations (Power Automate flows, async plugins).
/// Use instead of Thread.Sleep to reduce test flakiness.
/// </summary>
public static class WaitHelper
{
    /// <summary>
    /// Polls the getter function until it returns a non-null value or the timeout expires.
    /// </summary>
    public static async Task<T> WaitUntilAsync<T>(
        Func<T?> getter,
        TimeSpan timeout,
        TimeSpan pollInterval,
        string description = "condition") where T : class
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            var result = getter();
            if (result is not null) return result;
            await Task.Delay(pollInterval);
        }
        throw new TimeoutException(
            $"Timed out after {timeout.TotalSeconds}s waiting for: {description}");
    }

    /// <summary>
    /// Polls until the predicate returns true or the timeout expires.
    /// </summary>
    public static async Task WaitUntilTrueAsync(
        Func<bool> predicate,
        TimeSpan timeout,
        TimeSpan pollInterval,
        string description = "condition")
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            if (predicate()) return;
            await Task.Delay(pollInterval);
        }
        throw new TimeoutException(
            $"Timed out after {timeout.TotalSeconds}s waiting for: {description}");
    }
}
