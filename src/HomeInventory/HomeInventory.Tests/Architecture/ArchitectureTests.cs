using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Extensions;
using ArchUnitNET.Fluent;
using ArchUnitNET.Fluent.Conditions;
using ArchUnitNET.Fluent.Syntax.Elements.Types;
using ArchUnitNET.xUnitV3;
using HomeInventory.Domain.Primitives;
using HomeInventory.Modules.Interfaces;
using HomeInventory.Web.Framework;
using System.Text.RegularExpressions;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HomeInventory.Tests.Architecture;

[ArchitectureTest]
public class ArchitectureTests
{
    [Theory]
    [ClassData<ArchitectureExpectedDependenciesTheoryData>]
    public void Should_NotHaveBadDependencies(string name, string[] allowed) =>
        Types()
            .That().ResideInAssembly(AssemblyReferences.References[name].Assembly)
            .And().DoNotHaveNameEndingWith("Module")
            .And().DoNotHaveNameEndingWith("Modules")
            .And().DoNotHaveNameEndingWith("Mappings")
            .And().DoNotHaveNameEndingWith("HealthCheck")
            .Should().FollowCustomCondition(type => DependsOnlyOnNamespaces(type, allowed), "depend only on allowed namespaces")
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Assemblies_Should_HaveExpectedDependencies()
    {
        var expected = new ArchitectureExpectedDependenciesTheoryData();

        var actual = ApplicationLayers.Architecture.Assemblies.Where(static assembly => !assembly.IsOnlyReferenced);

        actual.Select(static assembly => assembly.FullName)
            .Should().BeSubsetOf(expected.Select(static row => AssemblyReferences.References[row.Data.Item1].Assembly.FullName));
    }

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

    [Fact]
    public void Endpoints_Should_BeSealedAndEndWithCarterModule() =>
        Classes()
            .That().AreAssignableTo(typeof(ApiCarterModule))
            .And().AreNotAbstract()
            .Should().BeSealed()
            .AndShould().HaveNameEndingWith("CarterModule")
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Domain_Should_NotDependOnFrameworks() =>
        Types()
            .That().Are(ApplicationLayers.Domain)
            .And().DoNotHaveNameEndingWith("Module")
            .Should().NotDependOnAny(TypesIn("Microsoft", "Ardalis", "Carter", "FluentValidation", "Serilog")
                .And().DoNotResideInNamespace("Microsoft.Extensions.ObjectPool"))
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Application_Should_NotDependOnPersistenceOrWebFrameworks() =>
        Types()
            .That().Are(ApplicationLayers.Application)
            .Should().NotDependOnAny(TypesIn("Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Ardalis", "Carter"))
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Interfaces_Should_StartWithI() =>
        Interfaces()
            .Should().HaveNameMatching("^I[A-Z]")
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Errors_Should_EndWithError() =>
        Classes()
            .That().AreAssignableTo(typeof(Error))
            .Should().HaveNameEndingWith("Error")
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void DomainEvents_Should_BeSealedAndEndWithDomainEvent() =>
        Classes()
            .That().AreAssignableTo(typeof(DomainEvent))
            .And().AreNot(typeof(DomainEvent))
            .Should().BeSealed()
            .AndShould().HaveNameEndingWith("DomainEvent")
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Namespaces_Should_StartWithProjectName() =>
        AssemblyReferences.References.Values
            .Select(static reference => Types()
                .That().ResideInAssembly(reference.Assembly)
                .Should().ResideInNamespaceOrBelow(reference.Namespace))
            .Cast<IArchRule>()
            .Aggregate(static (a, b) => a.And(b))
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void Repositories_Should_BeInternalAndSealed() =>
        Classes()
            .That().ImplementInterface(typeof(IReadOnlyRepository<>))
            .And().AreNotAbstract()
            .Should().BeInternal()
            .AndShould().BeSealed()
            .Check(ApplicationLayers.Architecture);

    [Fact]
    public void ValueObjects_Should_BeSealed() =>
        Classes()
            .That().ImplementInterface(typeof(IValueObject<>))
            .And().AreNotAbstract()
            .Should().BeSealed()
            .Check(ApplicationLayers.Architecture);

    private static GivenTypesConjunction TypesIn(params string[] namespaces) =>
        Types(includeReferenced: true)
            .That().ResideInNamespaceMatching($@"^({string.Join('|', namespaces.Select(Regex.Escape))})(\.|$)");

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
