using FakeXrmEasy.Plugins;
using FluentAssertions;
using Microsoft.Xrm.Sdk;
using Xunit;

namespace Bofor.D365.UnitTests.Plugins;

/// <summary>
/// Tests for the CaseValidationPlugin.
/// Verifies that the plugin enforces mandatory field rules on Case (Incident) creation.
/// </summary>
public class CaseValidationPluginTests : TestBase
{
    [Fact]
    [Trait("Category", "Validation")]
    [Trait("Entity", "Incident")]
    public void Create_CaseMissingPriority_ThrowsInvalidPluginExecutionException()
    {
        // Arrange: Case without the mandatory bfr_priority field
        var incident = new Entity("incident")
        {
            Id = Guid.NewGuid(),
            ["title"] = "Test Case",
            // bfr_priority intentionally omitted
        };

        var pluginContext = Context.GetDefaultPluginContext();
        pluginContext.MessageName = "Create";
        pluginContext.Stage = 20; // Pre-operation
        pluginContext.PrimaryEntityName = "incident";
        pluginContext.InputParameters["Target"] = incident;

        // Act
        var act = () => Context.ExecutePluginWith<CaseValidationPlugin>(pluginContext);

        // Assert
        act.Should().Throw<InvalidPluginExecutionException>()
            .WithMessage("*priority*");
    }

    [Fact]
    [Trait("Category", "Validation")]
    [Trait("Entity", "Incident")]
    public void Create_CaseWithPriority_DoesNotThrow()
    {
        // Arrange: valid Case with priority set
        var incident = new Entity("incident")
        {
            Id = Guid.NewGuid(),
            ["title"] = "Valid Case",
            ["bfr_priority"] = new OptionSetValue(1),
        };

        var pluginContext = Context.GetDefaultPluginContext();
        pluginContext.MessageName = "Create";
        pluginContext.Stage = 20;
        pluginContext.PrimaryEntityName = "incident";
        pluginContext.InputParameters["Target"] = incident;

        // Act & Assert
        Context.Invoking(c => c.ExecutePluginWith<CaseValidationPlugin>(pluginContext))
            .Should().NotThrow();
    }
}
