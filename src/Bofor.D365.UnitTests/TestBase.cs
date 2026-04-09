using FakeXrmEasy.Core;
using FakeXrmEasy.Core.Middleware;
using Microsoft.Xrm.Sdk;

namespace Bofor.D365.UnitTests;

/// <summary>
/// Shared base class for all unit tests.
/// Creates a fresh FakeXrmEasy context per test class.
///
/// LICENCE NOTE: RPL_1_5 is required for all commercial and client-delivery work.
/// NonCommercial is only permitted for personal/open-source projects.
/// </summary>
public abstract class TestBase
{
    protected IXrmFakedContext Context { get; }
    protected IOrganizationService Service { get; }

    protected TestBase()
    {
        Context = MiddlewareBuilder
            .New()
            .AddCrudOperations()
            .AddFakeMessageExecutors()
            .SetLicense(FakeXrmEasyLicense.RPL_1_5)  // Commercial licence — do not change to NonCommercial
            .Build();

        Service = Context.GetOrganizationService();
    }
}
