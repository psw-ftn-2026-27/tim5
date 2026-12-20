using Xunit;

namespace Host.Tests.DependencyTests;

// No Shared project may know about any module and Shared.Domain stays free of frameworks.
public class SharedKernelTests : BaseArchitectureTests
{
    [Theory]
    [MemberData(nameof(SharedProjectNames))]
    public void Shared_project_does_not_depend_on_any_module(string sharedProject)
    {
        var moduleAssemblies = Modules
            .SelectMany(module => Layers.Select(layer => $"{module}.{layer}"))
            .Append("Identity")
            .ToArray();
        AssertNoDependency(sharedProject, moduleAssemblies);
    }

    [Fact]
    public void Shared_jobs_contracts_depend_on_nothing()
    {
        AssertNoDependency("Shared.Jobs.Contracts",
            "Shared.Domain", "Shared.Api", "Shared.Infrastructure", "Shared.Jobs");
    }

    [Fact]
    public void Shared_mail_contracts_depend_on_nothing()
    {
        AssertNoDependency("Shared.Mail.Contracts",
            "Shared.Domain", "Shared.Api", "Shared.Infrastructure", "Shared.Jobs.Contracts", "Shared.Jobs", "Shared.Mail");
    }

    [Fact]
    public void Shared_domain_is_framework_free()
    {
        AssertNoNamespaceDependency("Shared.Domain", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore");
    }
}
