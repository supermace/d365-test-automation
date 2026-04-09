using Microsoft.Extensions.Configuration;
using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Xunit;

namespace Bofor.D365.ApiTests;

/// <summary>
/// Base class for all Dataverse API tests.
/// Manages the ServiceClient lifecycle and automatic test record cleanup.
///
/// GDPR NOTE (Terveystalo): All records created by tests must use synthetic data only.
/// The _cleanup list ensures records are deleted after each test.
/// If a test fails before cleanup, the nightly cleanup script in scripts/cleanup-test-records.ps1
/// will remove orphaned [TEST] prefix records.
/// </summary>
public abstract class ApiTestBase : IAsyncLifetime
{
    protected ServiceClient Client { get; private set; } = null!;
    private readonly List<EntityReference> _cleanup = new();

    public async Task InitializeAsync()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.test.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        Client = DataverseClientFactory.Create(config);
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        // Delete all test records in reverse creation order
        foreach (var record in _cleanup.AsEnumerable().Reverse())
        {
            try
            {
                Client.Delete(record.LogicalName, record.Id);
            }
            catch (Exception ex)
            {
                // Log but don't fail — orphaned records are handled by nightly cleanup
                Console.WriteLine($"[Cleanup warning] Could not delete {record.LogicalName} {record.Id}: {ex.Message}");
            }
        }
        Client.Dispose();
        await Task.CompletedTask;
    }

    /// <summary>
    /// Creates a Dataverse record and registers it for automatic cleanup after the test.
    /// </summary>
    protected Guid CreateRecord(Entity entity)
    {
        var id = Client.Create(entity);
        _cleanup.Add(new EntityReference(entity.LogicalName, id));
        return id;
    }

    /// <summary>
    /// Retrieves a Dataverse record by ID with specified columns.
    /// </summary>
    protected Entity RetrieveRecord(string logicalName, Guid id, params string[] columns)
    {
        var columnSet = columns.Length > 0 ? new ColumnSet(columns) : new ColumnSet(true);
        return Client.Retrieve(logicalName, id, columnSet);
    }
}
