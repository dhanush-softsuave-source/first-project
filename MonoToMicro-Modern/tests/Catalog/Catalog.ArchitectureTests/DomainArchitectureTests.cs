using Xunit;

namespace Catalog.ArchitectureTests;

public class DomainArchitectureTests
{
    [Fact]
    public void DomainLayer_ShouldNotReferenceInfrastructure()
    {
        var domainAssembly = typeof(MonoToMicro.Catalog.Domain.Entities.Product).Assembly;
        var referencedAssemblies = domainAssembly.GetReferencedAssemblies();

        Assert.DoesNotContain(referencedAssemblies, a => a.Name != null && a.Name.Contains("Infrastructure"));
    }
}
