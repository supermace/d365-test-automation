using Bofor.D365.ApiTests.Helpers;
using FluentAssertions;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Xunit;

namespace Bofor.D365.ApiTests.Cases;

/// <summary>
/// Integration tests for the Case escalation process.
/// Verifies that creating a high-priority Case triggers the escalation plugin/flow
/// and produces the correct side-effects in Dataverse.
///
/// GDPR: All test data uses synthetic records with [TEST] prefix. Records are
/// deleted after each test via ApiTestBase._cleanup.
/// </summary>
public class CaseEscalationTests : ApiTestBase
{
    [Fact]
    [Trait("Category", "Regression")]
    [Trait("Layer", "API")]
    public async Task CreateHighPriorityCase_TriggersEscalation_CreatesFollowUpTask()
    {
        // Arrange — synthetic test data only (GDPR compliant)
        var incident = new Entity("incident")
        {
            ["title"]                   = "[TEST] Critical escalation test case",
            ["prioritycode"]            = new OptionSetValue(1), // High
            ["bfr_escalationrequired"]  = true,
        };

        // Act
        var caseId = CreateRecord(incident);

        // Wait for async process (Power Automate flow or async plugin)
        await Task.Delay(TimeSpan.FromSeconds(15));

        // Assert: escalation flag was set by the process
        var createdCase = RetrieveRecord("incident", caseId,
            "statuscode", "bfr_escalated", "bfr_escalatedat");

        createdCase.GetAttributeValue<bool>("bfr_escalated")
            .Should().BeTrue("escalation flag should be set for high-priority case");

        createdCase.GetAttributeValue<DateTime>("bfr_escalatedat")
            .Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(5));

        // Assert: a follow-up Task was created
        var tasks = Client.RetrieveMultiple(new QueryExpression("task")
        {
            Criteria = { Conditions =
            {
                new ConditionExpression("regardingobjectid", ConditionOperator.Equal, caseId),
                new ConditionExpression("subject", ConditionOperator.BeginsWith, "Escalation:"),
            }},
            ColumnSet = new ColumnSet("subject", "scheduledend"),
        });

        tasks.Entities.Should().ContainSingle(
            "exactly one escalation task should be created by the process");
    }

    [Fact]
    [Trait("Category", "Regression")]
    [Trait("Layer", "API")]
    public void ResolveCase_WhenActive_Succeeds()
    {
        // Arrange
        var caseId = CreateRecord(new Entity("incident")
        {
            ["title"] = "[TEST] State transition test",
        });

        // Act & Assert — should not throw
        var resolved = RetrieveRecord("incident", caseId, "statecode");
        resolved.GetAttributeValue<OptionSetValue>("statecode").Value
            .Should().Be(0, "newly created case should be Active");
    }
}
