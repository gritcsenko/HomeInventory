using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Tests.Systems.Persistence;

/// <summary>
/// Creates models with whole, non-negative amounts and names of predefined units.
/// </summary>
internal sealed class ProductAmountModelCustomization : ICustomization
{
    public void Customize(IFixture fixture) =>
        fixture.Customize<ProductAmountModel>(static c => c
            .With<decimal, uint>(static m => m.Value, static v => v)
            .With<string, AmountUnit>(static m => m.UnitName, static u => u.Name));
}
