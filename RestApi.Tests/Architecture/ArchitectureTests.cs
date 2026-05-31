using Domain.Products;
using NetArchTest.Rules;

namespace RestApi.Tests.Architecture;

public sealed class ArchitectureTests
{
    [Fact]
    public void DomainShouldNotDependOnOuterLayers()
    {
        var result = Types.InAssembly(typeof(Product).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Data", "RestApi", "GraphqlApi")
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Domain must not depend on outer layers. Offending types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
