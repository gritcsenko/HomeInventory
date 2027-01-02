using HomeInventory.Tests.Systems.Modules;
using HomeInventory.Web.Authorization.Dynamic;
using HomeInventory.Web.Modules;

namespace HomeInventory.Tests.Presentation.Web;

public sealed class PermissionCarterModuleTestsGivenContext(BaseTest test) : BaseApiModuleGivenTestContext<PermissionCarterModuleTestsGivenContext, PermissionCarterModule>(test)
{
    public PermissionCarterModuleTestsGivenContext Permissions(out IVariable<IReadOnlyCollection<PermissionType>> permissionTypesVar) =>
        New(out permissionTypesVar, () => [.. CreateMany<PermissionType>(3)]);

    public PermissionCarterModuleTestsGivenContext PermissionList(out IVariable<PermissionList> permissionListVar, IVariable<IReadOnlyCollection<PermissionType>> permissionTypesVar) =>
        New(out permissionListVar, permissionTypesVar, types => [.. types]);
}
