using ArchUnitNET.Domain;
using ArchUnitNET.Fluent.Syntax.Elements.Types;
using ArchUnitNET.Loader;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace HomeInventory.Tests.Architecture;

public static class ApplicationLayers
{
    public static ArchUnitNET.Domain.Architecture Architecture { get; } = new ArchLoader()
        .LoadAssembliesRecursively(
            [AssemblyReferences.Api.Assembly],
            static assembly => assembly.Name.Name.StartsWith("HomeInventory.", StringComparison.Ordinal)
                ? FilterResult.LoadAndContinue
                : FilterResult.DontLoadAndStop)
        .Build();

    public static IObjectProvider<IType> Core { get; } =
        CreateLayer("Core Layer", AssemblyReferences.Core);

    public static IObjectProvider<IType> ModulesSdk { get; } =
        CreateLayer("Modules SDK Layer", AssemblyReferences.Modules, AssemblyReferences.ModulesInterfaces);

    public static IObjectProvider<IType> Domain { get; } =
        CreateLayer("Domain Layer", AssemblyReferences.Domain, AssemblyReferences.DomainPrimitives, AssemblyReferences.DomainStorageManagement, AssemblyReferences.DomainUserManagement);

    public static IObjectProvider<IType> Application { get; } =
        CreateLayer("Application Layer", AssemblyReferences.Application, AssemblyReferences.ApplicationFramework, AssemblyReferences.ApplicationStorageManagement, AssemblyReferences.ApplicationStorageManagementInterfaces, AssemblyReferences.ApplicationUserManagement, AssemblyReferences.ApplicationUserManagementInterfaces);

    public static IObjectProvider<IType> Infrastructure { get; } =
        CreateLayer("Infrastructure Layer", AssemblyReferences.Infrastructure, AssemblyReferences.InfrastructureFramework, AssemblyReferences.InfrastructureStorageManagement, AssemblyReferences.InfrastructureUserManagement);

    public static IObjectProvider<IType> Web { get; } =
        CreateLayer("Web Layer", AssemblyReferences.Web, AssemblyReferences.WebFramework, AssemblyReferences.WebStorageManagement, AssemblyReferences.WebUserManagement);

    private static GivenTypesConjunctionWithDescription CreateLayer(string name, params IAssemblyReference[] references) =>
        Types()
            .That()
            .ResideInAssembly(references[0].Assembly, [.. references[1..].Select(r => r.Assembly)])
            .As(name);
}
