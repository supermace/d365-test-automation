using FluentAssertions;
using Xunit;

namespace Bofor.D365.UnitTests.Activities;

/// <summary>
/// Data-driven tests for the RiskScoreActivity custom workflow activity.
/// Uses xUnit Theory/InlineData to cover boundary values efficiently.
/// </summary>
public class RiskScoreActivityTests : TestBase
{
    [Theory]
    [Trait("Category", "Calculation")]
    [InlineData(5, 3, 2, 30)]    // severity × probability × impact
    [InlineData(1, 1, 1, 1)]     // minimum values
    [InlineData(5, 5, 5, 125)]   // maximum values
    [InlineData(0, 5, 5, 0)]     // zero severity = zero risk
    public void Calculate_RiskScore_ReturnsExpectedValue(
        int severity, int probability, int impact, int expectedScore)
    {
        // Arrange
        var inputs = new Dictionary<string, object>
        {
            ["Severity"]    = severity,
            ["Probability"] = probability,
            ["Impact"]      = impact,
        };

        // Act
        var outputs = Context.ExecuteCodeActivity<RiskScoreActivity>(inputs);

        // Assert
        outputs["RiskScore"].Should().Be(expectedScore,
            $"severity({severity}) × probability({probability}) × impact({impact}) should equal {expectedScore}");
    }
}
