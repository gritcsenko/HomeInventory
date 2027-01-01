using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

[UnitTest]
public sealed class AmountTests() : BaseValueObjectTests<AmountTestsGivenContext, Amount, decimal, AmountUnit>(static t => new(t));

public sealed class AmountTestsGivenContext : GivenContext<AmountTestsGivenContext, Amount, decimal, AmountUnit>
{
    public AmountTestsGivenContext(BaseTest test)
        : base(test) =>
        Customize<AmountUnitCustomization>();

    protected override Amount CreateSut(decimal arg1, AmountUnit arg2) => new(arg1, arg2);
}
