using HomeInventory.Domain.ValueObjects;
using HomeInventory.Tests.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain;

/// <summary>
/// Lets the fixture create storage areas with products and valid amounts.
/// </summary>
internal sealed class StorageAreaCustomization : ICustomization
{
    public void Customize(IFixture fixture) =>
        fixture
            .CustomizeId<StorageAreaId>()
            .Customize(new AmountCustomization());
}
