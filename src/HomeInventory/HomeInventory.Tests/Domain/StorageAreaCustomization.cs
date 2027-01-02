using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Tests.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain;

/// <summary>
/// Lets the fixture create storage areas with products and amounts in units that can measure products.
/// </summary>
internal sealed class StorageAreaCustomization : ICustomization
{
    public void Customize(IFixture fixture)
    {
        var units = EnumerationItemsCollection.CreateFor<AmountUnit>()
            .Where(static unit => unit.Measurement != MeasurementType.Temperature)
            .ToArray();
        fixture
            .CustomizeId<StorageAreaId>()
            .Customize(new AmountCustomization())
            .CustomizeFromFactory(() => units.Shuffle().First());
    }
}
