using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

/// <summary>
/// Hands out the predefined units in random order, each of them once.
/// </summary>
internal sealed class AmountUnitCustomization : ICustomization
{
    public void Customize(IFixture fixture)
    {
        var units = new Queue<AmountUnit>(EnumerationItemsCollection.CreateFor<AmountUnit>().Shuffle());
        fixture.CustomizeFromFactory(units.Dequeue);
    }
}
