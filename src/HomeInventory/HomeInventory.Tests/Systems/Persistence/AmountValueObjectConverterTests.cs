using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class AmountValueObjectConverterTests : IAsyncLifetime
{
    private readonly InternalAmountValueObjectConverterTests _test = new();

    public async ValueTask DisposeAsync()
    {
        await _test.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public ValueTask InitializeAsync() => _test.InitializeAsync();

    [Fact]
    public void TryConvert() => _test.TryConvert();
}

internal class InternalAmountValueObjectConverterTests() : BaseTest<AmountValueObjectConverterTestsGivenContext>(static t => new(t))
{
    public void TryConvert()
    {
        Given
            .New<Amount>(out var amountVar)
            .New<ProductAmountModel>(out var amountModelVar)
            .SubstituteFor(out IVariable<IAmountFactory> factoryVar, amountVar,
                (factory, amount) => factory
                    .Create(Arg.Any<decimal>(), Arg.Any<AmountUnit>())
                    .Returns(amount))
            .Sut(out var sutVar, factoryVar);

        When
            .Invoked(sutVar, amountModelVar, (sut, amount) => sut.TryConvert(amount))
            .Result(amountVar, (r, a) => r.Should().BeSuccess(x => x.Should().BeSameAs(a)));
    }
}

internal sealed class AmountValueObjectConverterTestsGivenContext : GivenContext<AmountValueObjectConverterTestsGivenContext, AmountObjectConverter, IAmountFactory>
{
    public AmountValueObjectConverterTestsGivenContext(BaseTest test)
        : base(test)
    {
        var random = new Random();
        var units = EnumerationItemsCollection.CreateFor<AmountUnit>();
        test.AutoFaker
            .CustomizeFromFactory(() => random.Peek(units).ThrowIfNone(() => new InvalidOperationException("No units")))
            .CustomizeFromFactory<ProductAmountModel, decimal, AmountUnit>(static (value, unit) => new() { Value = value, UnitName = unit.Name })
            .CustomizeFromFactory<Amount, decimal, AmountUnit>(static (value, unit) => new(value, unit));
    }

    protected override AmountObjectConverter CreateSut(IAmountFactory factory) => new(factory);
}
