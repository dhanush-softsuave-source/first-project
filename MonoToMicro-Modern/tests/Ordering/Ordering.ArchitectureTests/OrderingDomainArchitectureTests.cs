using Xunit;

namespace Ordering.ArchitectureTests;

public class OrderingDomainArchitectureTests
{
    [Fact]
    public void DomainLayer_ShouldNotReferenceInfrastructure()
    {
        var domainAssembly = typeof(MonoToMicro.Ordering.Domain.Entities.Order).Assembly;
        var referencedAssemblies = domainAssembly.GetReferencedAssemblies();

        Assert.DoesNotContain(referencedAssemblies, a => a.Name != null && a.Name.Contains("Infrastructure"));
    }
}
