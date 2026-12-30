using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Systems.Modules;

public abstract class BaseApiModuleTests<TGiven> : BaseTest<TGiven>
    where TGiven : GivenContext<TGiven>
{
    protected BaseApiModuleTests(Func<BaseTest, TGiven> createGiven)
        : base(createGiven) =>
        AutoFaker
            .CustomizeId<UserId>()
            .CustomizeEmail();
}
