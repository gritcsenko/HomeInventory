using HomeInventory.Api;
using HomeInventory.Application;
using HomeInventory.Application.Framework;
using HomeInventory.Application.StorageManagement;
using HomeInventory.Application.StorageManagement.Interfaces;
using HomeInventory.Application.UserManagement;
using HomeInventory.Application.UserManagement.Interfaces;
using HomeInventory.Contracts;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Contracts.StorageManagement.Validators;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Contracts.UserManagement.Validators;
using HomeInventory.Contracts.Validations;
using HomeInventory.Domain;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Infrastructure;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.StorageManagement;
using HomeInventory.Infrastructure.UserManagement;
using HomeInventory.Logging;
using HomeInventory.Modules;
using HomeInventory.Modules.Interfaces;
using HomeInventory.Web;
using HomeInventory.Web.Framework;
using HomeInventory.Web.StorageManagement;
using HomeInventory.Web.UserManagement;

namespace HomeInventory.Tests.Architecture;

public static class AssemblyReferences
{
    public static IAssemblyReference Core { get; } = new BaseAssemblyReference(typeof(Execute));
    public static IAssemblyReference DomainPrimitives { get; } = new BaseAssemblyReference(typeof(ValueObject<>));
    public static IAssemblyReference Domain { get; } = new BaseAssemblyReference(typeof(DomainModule));
    public static IAssemblyReference Application { get; } = new BaseAssemblyReference(typeof(BaseHealthCheck));
    public static IAssemblyReference ApplicationFramework { get; } = new BaseAssemblyReference(typeof(IDomainEventNotification));
    public static IAssemblyReference WebStorageManagement { get; } = new BaseAssemblyReference(typeof(WebStorageManagementModule));
    public static IAssemblyReference WebUserManagement { get; } = new BaseAssemblyReference(typeof(WebUserManagementModule));
    public static IAssemblyReference ContractValidations { get; } = new BaseAssemblyReference(typeof(ContractsValidationsModule));
    public static IAssemblyReference Infrastructure { get; } = new BaseAssemblyReference(typeof(InfrastructureDatabaseModule));
    public static IAssemblyReference Api { get; } = new BaseAssemblyReference(typeof(LoggingModule));
    public static IAssemblyReference Web { get; } = new BaseAssemblyReference(typeof(WebModule));
    public static IAssemblyReference WebFramework { get; } = new BaseAssemblyReference(typeof(ApiCarterModule));
    public static IAssemblyReference Contracts { get; } = new BaseAssemblyReference(typeof(LoginRequest));
    public static IAssemblyReference ContractsStorageManagement { get; } = new BaseAssemblyReference(typeof(PutProductRequest));
    public static IAssemblyReference ContractsUserManagement { get; } = new BaseAssemblyReference(typeof(RegisterRequest));
    public static IAssemblyReference ContractsStorageManagementValidators { get; } = new BaseAssemblyReference(typeof(ContractsStorageManagementValidatorsModule));
    public static IAssemblyReference ContractsUserManagementValidators { get; } = new BaseAssemblyReference(typeof(ContractsUserManagementValidatorsModule));
    public static IAssemblyReference Logging { get; } = new BaseAssemblyReference(typeof(ReadableStackTraceEnricher));
    public static IAssemblyReference Modules { get; } = new BaseAssemblyReference(typeof(ModulesHost));
    public static IAssemblyReference ModulesInterfaces { get; } = new BaseAssemblyReference(typeof(IModule));
    public static IAssemblyReference ApplicationStorageManagement { get; } = new BaseAssemblyReference(typeof(ApplicationStorageManagementModule));
    public static IAssemblyReference ApplicationUserManagement { get; } = new BaseAssemblyReference(typeof(ApplicationUserManagementModule));
    public static IAssemblyReference ApplicationStorageManagementInterfaces { get; } = new BaseAssemblyReference(typeof(IStorageAreaService));
    public static IAssemblyReference ApplicationUserManagementInterfaces { get; } = new BaseAssemblyReference(typeof(IUserService));
    public static IAssemblyReference InfrastructureFramework { get; } = new BaseAssemblyReference(typeof(IDatabaseContext));
    public static IAssemblyReference InfrastructureStorageManagement { get; } = new BaseAssemblyReference(typeof(InfrastructureStorageManagementModule));
    public static IAssemblyReference InfrastructureUserManagement { get; } = new BaseAssemblyReference(typeof(InfrastructureUserManagementModule));
    public static IAssemblyReference DomainStorageManagement { get; } = new BaseAssemblyReference(typeof(Stock));
    public static IAssemblyReference DomainUserManagement { get; } = new BaseAssemblyReference(typeof(User));

    public static readonly IReadOnlyDictionary<string, IAssemblyReference> References = new Dictionary<string, IAssemblyReference>
    {
        [nameof(Core)] = Core,
        [nameof(Application)] = Application,
        [nameof(ApplicationFramework)] = ApplicationFramework,
        [nameof(WebStorageManagement)] = WebStorageManagement,
        [nameof(WebUserManagement)] = WebUserManagement,
        [nameof(ContractValidations)] = ContractValidations,
        [nameof(Infrastructure)] = Infrastructure,
        [nameof(Api)] = Api,
        [nameof(Web)] = Web,
        [nameof(WebFramework)] = WebFramework,
        [nameof(DomainPrimitives)] = DomainPrimitives,
        [nameof(Domain)] = Domain,
        [nameof(Contracts)] = Contracts,
        [nameof(ContractsStorageManagement)] = ContractsStorageManagement,
        [nameof(ContractsUserManagement)] = ContractsUserManagement,
        [nameof(ContractsStorageManagementValidators)] = ContractsStorageManagementValidators,
        [nameof(ContractsUserManagementValidators)] = ContractsUserManagementValidators,
        [nameof(Logging)] = Logging,
        [nameof(Modules)] = Modules,
        [nameof(ModulesInterfaces)] = ModulesInterfaces,
        [nameof(ApplicationStorageManagement)] = ApplicationStorageManagement,
        [nameof(ApplicationUserManagement)] = ApplicationUserManagement,
        [nameof(ApplicationStorageManagementInterfaces)] = ApplicationStorageManagementInterfaces,
        [nameof(ApplicationUserManagementInterfaces)] = ApplicationUserManagementInterfaces,
        [nameof(InfrastructureFramework)] = InfrastructureFramework,
        [nameof(InfrastructureStorageManagement)] = InfrastructureStorageManagement,
        [nameof(InfrastructureUserManagement)] = InfrastructureUserManagement,
        [nameof(DomainStorageManagement)] = DomainStorageManagement,
        [nameof(DomainUserManagement)] = DomainUserManagement,
    };
}
