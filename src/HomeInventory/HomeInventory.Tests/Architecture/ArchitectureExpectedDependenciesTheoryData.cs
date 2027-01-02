using System.Diagnostics.CodeAnalysis;

namespace HomeInventory.Tests.Architecture;

[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
public sealed class ArchitectureExpectedDependenciesTheoryData : TheoryData<string, string[]>
{
    private static readonly string[] _allowedNamespaces =
    [
        "",
        "System",
        "FluentValidation",
        "Carter",
        "Serilog",
        "MediatR",
        "Microsoft",
        "AutoMapper",
        "Ardalis",
    ];

    public ArchitectureExpectedDependenciesTheoryData()
    {
        var contracts = AssemblyReferences.Contracts;
        var contractsUserManagement = AssemblyReferences.ContractsUserManagement;
        var contractsUserManagementValidators = AssemblyReferences.ContractsUserManagementValidators;
        var modules = AssemblyReferences.Modules;
        var modulesInterfaces = AssemblyReferences.ModulesInterfaces;
        var applicationUserManagement = AssemblyReferences.ApplicationUserManagement;

        Add(AssemblyReferences.Core, []);
        Add(contractsUserManagement, []);
        Add(contractsUserManagementValidators,
        [
            contractsUserManagement,
            AssemblyReferences.WebFramework,
            AssemblyReferences.Core,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.Logging,
        [
            AssemblyReferences.Core,
        ]);
        Add(contracts, []);
        Add(AssemblyReferences.ContractValidations,
        [
            contracts,
            AssemblyReferences.WebFramework,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.DomainPrimitives,
        [
            AssemblyReferences.Core,
        ]);
        Add(AssemblyReferences.Domain,
        [
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modules,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.Application,
        [
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modules,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.WebUserManagement,
        [
            AssemblyReferences.Application,
            AssemblyReferences.ContractValidations, contracts,
            AssemblyReferences.WebFramework,
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            contractsUserManagement,
            modules,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.Infrastructure,
        [
            AssemblyReferences.Application,
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modules,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.ApplicationFramework,
        [
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.ApplicationUserManagementInterfaces,
        [
            AssemblyReferences.ApplicationFramework,
            AssemblyReferences.DomainUserManagement,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
        ]);
        Add(applicationUserManagement,
        [
            AssemblyReferences.ApplicationUserManagementInterfaces,
            AssemblyReferences.ApplicationFramework,
            AssemblyReferences.DomainUserManagement,
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.DomainStorageManagement,
        [
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
        ]);
        Add(AssemblyReferences.DomainUserManagement,
        [
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
        ]);
        Add(AssemblyReferences.InfrastructureFramework,
        [
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
        ]);
        Add(AssemblyReferences.InfrastructureStorageManagement,
        [
            AssemblyReferences.InfrastructureFramework,
            AssemblyReferences.DomainStorageManagement,
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.InfrastructureUserManagement,
        [
            AssemblyReferences.ApplicationUserManagementInterfaces,
            AssemblyReferences.ApplicationFramework,
            AssemblyReferences.InfrastructureFramework,
            AssemblyReferences.Infrastructure,
            AssemblyReferences.DomainUserManagement,
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modulesInterfaces,
        ], "BCrypt");
        Add(modulesInterfaces, []);
        Add(modules,
        [
            modulesInterfaces,
            AssemblyReferences.Core,
        ]);
        Add(AssemblyReferences.WebFramework,
        [
            AssemblyReferences.ApplicationFramework,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modulesInterfaces,
        ]);
        Add(AssemblyReferences.Web,
        [
            AssemblyReferences.Application,
            AssemblyReferences.ApplicationUserManagementInterfaces,
            AssemblyReferences.ApplicationFramework,
            contracts,
            AssemblyReferences.WebFramework,
            AssemblyReferences.DomainUserManagement,
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Core,
            modulesInterfaces,
        ], "HealthChecks", "Scalar");

        Add(AssemblyReferences.Api,
        [
            AssemblyReferences.Application,
            AssemblyReferences.Web,
            AssemblyReferences.Infrastructure,
            AssemblyReferences.WebUserManagement,
            applicationUserManagement,
            AssemblyReferences.WebFramework,
            contractsUserManagementValidators,
            AssemblyReferences.ContractValidations,
            AssemblyReferences.Domain,
            AssemblyReferences.DomainPrimitives,
            AssemblyReferences.Logging,
            AssemblyReferences.Core,
            modules,
            modulesInterfaces,
        ]);
    }

    private void Add(IAssemblyReference reference, IAssemblyReference[] allowed, params string[] allowedPackages)
    {
        var namespaces = allowed.Concat(reference).Select(r => r.Namespace).Concat(_allowedNamespaces).Concat(allowedPackages).ToArray();

        var name = AssemblyReferences.References.First(p => p.Value == reference).Key;

        Add(name, namespaces);
    }
}
