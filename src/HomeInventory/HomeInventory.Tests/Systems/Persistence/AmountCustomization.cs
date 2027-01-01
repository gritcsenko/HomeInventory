using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Systems.Persistence;

internal sealed class AmountCustomization : ICustomization
{
    public void Customize(IFixture fixture)
    {
        var rnd = new Random();
        var items = EnumerationItemsCollection.CreateFor<AmountUnit>();
        fixture.Customize<AmountUnit>(c => c.FromFactory(() => rnd.Peek(items).ThrowIfNone(() => new InvalidOperationException("No units"))));
        fixture.Customize<Amount>(static c => c.FromFactory<decimal, AmountUnit>(static (v, u) => new(v, u)));
    }
}
