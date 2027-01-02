using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Mapping;
using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Tests.Domain.ValueObjects;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class AmountObjectConverterTests : IAsyncLifetime
{
    private readonly InternalAmountObjectConverterTests _test = new();

    public async ValueTask DisposeAsync()
    {
        await _test.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public ValueTask InitializeAsync() => _test.InitializeAsync();

    [Fact]
    public void TryConvert() => _test.TryConvert();
}

internal class InternalAmountObjectConverterTests() : BaseTest<AmountObjectConverterTestsGivenContext>(static t => new(t))
{
    public void TryConvert()
    {
        Given
            .New<Amount>(out var amountVar)
            .New<AmountModel>(out var amountModelVar)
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

internal sealed class AmountObjectConverterTestsGivenContext : GivenContext<AmountObjectConverterTestsGivenContext, AmountObjectConverter, IAmountFactory>
{
    public AmountObjectConverterTestsGivenContext(BaseTest test)
        : base(test) =>
        Customize<AmountUnitCustomization>()
            .Customize<AmountModelCustomization>()
            .Customize<AmountCustomization>();

    protected override AmountObjectConverter CreateSut(IAmountFactory factory) => new(factory);

    private sealed class AmountModelCustomization : ICustomization
    {
        public void Customize(IFixture fixture) =>
            fixture.Customize<AmountModel>(static c => c
                .With<string, AmountUnit>(static m => m.UnitName, static u => u.Name));
    }

    private sealed class AmountCustomization : ICustomization
    {
        public void Customize(IFixture fixture) => fixture.Customize<Amount>(static c => c.FromFactory<decimal, AmountUnit>(static (v, u) => new(v, u)));
    }
}
