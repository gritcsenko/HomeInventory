using Carter;
using HomeInventory.Web.Framework;

namespace HomeInventory.Contracts.StorageManagement.Validators;

public sealed class ContractsStorageManagementValidatorsModule : BaseModuleWithCarter
{
    public override void Configure(CarterConfigurator configurator) => AddValidatorsFromCurrentAssembly(configurator);
}
