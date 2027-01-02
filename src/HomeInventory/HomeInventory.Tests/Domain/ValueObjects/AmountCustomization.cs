using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

/// <summary>
/// Creates whole, non-negative amounts, which are valid for every unit.
/// </summary>
internal sealed class AmountCustomization : ICustomization
{
    public void Customize(IFixture fixture) =>
        fixture
            .Customize(new AmountUnitCustomization())
            .CustomizeFromFactory<Amount, uint, AmountUnit>(static (value, unit) => new(value, unit));
}
