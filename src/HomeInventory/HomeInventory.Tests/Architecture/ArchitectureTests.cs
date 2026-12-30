using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Extensions;
using ArchUnitNET.Fluent;
using ArchUnitNET.Fluent.Conditions;
using ArchUnitNET.xUnitV3;
using HomeInventory.Modules.Interfaces;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HomeInventory.Tests.Architecture;

[ArchitectureTest]
public class ArchitectureTests
{
    [Theory]
    [ClassData<ArchitectureExpectedDependenciesTheoryData>]
    public void Should_NotHaveBadDependencies(string name, string[] allowed) =>
        Types()
            .That().ResideInAssembly(ArchitectureExpectedDependenciesTheoryData.References[name].Assembly)
            .And().DoNotHaveNameEndingWith("Module")
            .And().DoNotHaveNameEndingWith("Modules")
            .And().DoNotHaveNameEndingWith("Mappings")
            .And().DoNotHaveNameEndingWith("HealthCheck")
            .Should().FollowCustomCondition(type => DependsOnlyOnNamespaces(type, allowed), "depend only on allowed namespaces")
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Layers_Dependencies() =>
        LayerDependencies.GetAllLayers()
            .SelectMany(layer =>
                LayerDependencies.NotDependsOn(layer)
                    .Select(unwanted => Types()
                        .That()
                        .Are(layer)
                        .Should()
                        .NotDependOnAny(unwanted)))
            .Cast<IArchRule>()
            .Aggregate((a, b) => a.And(b))
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Services_Should_BeInternalAndSealed() =>
        Classes()
            .That().HaveNameEndingWith("Service")
            .And().AreNotAbstract()
            .Should().BeInternal()
            .AndShould().BeSealed()
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Validators_Should_BeInternalAndSealed() =>
        Classes()
            .That().HaveNameEndingWith("Validator")
            .Should().BeInternal()
            .AndShould().BeSealed()
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Messages_Should_BeSealed() =>
        Classes()
            .That().HaveNameMatching("(Request|Response|Command|Query)$")
            .Should().BeSealed()
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Modules_Should_EndWithModule() =>
        Classes()
            .That().AreAssignableTo(typeof(BaseModule))
            .And().AreNotAbstract()
            .Should().BeSealed()
            .AndShould().HaveNameEndingWith("Module")
            .Check(ApplicationLayers.Architecture);

    private static ConditionResult DependsOnlyOnNamespaces(IType type, string[] allowed)
    {
        var unexpected = type.GetTypeDependencies()
            .Where(dependency => dependency is not GenericParameter && !allowed.Any(dependency.ResidesInNamespaceOrBelow))
            .Select(static dependency => dependency.FullName)
            .Distinct()
            .ToArray();

        return new(type, unexpected.Length == 0, $"depends on {string.Join(", ", unexpected)}");
    }
}
