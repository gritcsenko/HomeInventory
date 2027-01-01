using System.Globalization;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

[UnitTest]
public class AmountUnitTests : BaseTest
{
    private static readonly EnumerationItemsCollection<AmountUnit> _items = EnumerationItemsCollection.CreateFor<AmountUnit>();

    [Fact]
    public void Items_Should_NotBeEmpty() => _items.Should().NotBeEmpty();

    [Fact]
    public void CreateShouldPassTheCallerMemberNameAndType()
    {
        var type = MeasurementType.Create();
        var sut = AmountUnit.Create(type);

        sut.Name.Should().Be(nameof(CreateShouldPassTheCallerMemberNameAndType));
        sut.Measurement.Should().BeSameAs(type);
    }

    [Fact]
    public void CreatedShouldContainSuppliedId()
    {
        var expected = Ulid.NewUlid();
        var supplier = Substitute.For<IIdSupplier<Ulid>>();
        supplier.Supply().Returns(expected);
        var type = MeasurementType.Create();
        var sut = AmountUnit.Create(type, supplier);

        sut.Value.Should().Be(expected);
    }

    [Fact]
    public void CreatedScaledShouldContainSuppliedId()
    {
        var scale = Fixture.Create<decimal>();
        var expected = Ulid.NewUlid();
        var supplier = Substitute.For<IIdSupplier<Ulid>>();
        supplier.Supply().Returns(expected);
        var type = MeasurementType.Create();
        var baseUnit = AmountUnit.Create(type);
        var sut = AmountUnit.Create(baseUnit, x => x * scale, supplier);

        sut.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(nameof(AmountUnit.Kelvin), "0", "0")]
    [InlineData(nameof(AmountUnit.Celsius), "-273.15", "0")]
    [InlineData(nameof(AmountUnit.Celsius), "0", "273.15")]
    [InlineData(nameof(AmountUnit.Celsius), "100", "373.15")]
    [InlineData(nameof(AmountUnit.Piece), "3", "3")]
    [InlineData(nameof(AmountUnit.CubicMeter), "1", "1")]
    [InlineData(nameof(AmountUnit.Liter), "1", "0.001")]
    [InlineData(nameof(AmountUnit.MilliLiter), "1", "0.000001")]
    [InlineData(nameof(AmountUnit.MicroLiter), "1", "0.000000001")]
    [InlineData(nameof(AmountUnit.Minim), "1", "0.000000061611519921875")]
    [InlineData(nameof(AmountUnit.FluidDram), "1", "0.0000036966911953125")]
    [InlineData(nameof(AmountUnit.Teaspoon), "1", "0.00000492892159375")]
    [InlineData(nameof(AmountUnit.Tablespoon), "1", "0.00001478676478125")]
    [InlineData(nameof(AmountUnit.FluidOunce), "1", "0.0000295735295625")]
    [InlineData(nameof(AmountUnit.Shot), "1", "0.00004436029434375")]
    [InlineData(nameof(AmountUnit.Gill), "1", "0.00011829411825")]
    [InlineData(nameof(AmountUnit.Cup), "1", "0.0002365882365")]
    [InlineData(nameof(AmountUnit.Pint), "1", "0.000473176473")]
    [InlineData(nameof(AmountUnit.Quart), "1", "0.000946352946")]
    [InlineData(nameof(AmountUnit.Pottle), "1", "0.001892705892")]
    [InlineData(nameof(AmountUnit.Gallon), "1", "0.003785411784")]
    public void ToBase_Should_ConvertToBaseUnit(string unitName, string value, string expected)
    {
        var sut = _items.Single(unit => unit.Name == unitName);

        var actual = sut.ToBase(decimal.Parse(value, CultureInfo.InvariantCulture));

        actual.Should().Be(decimal.Parse(expected, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void FieldsShouldHaveMatchedName()
    {
        var fields = typeof(AmountUnit).GetFieldsOfType<AmountUnit>().ToArray();

        fields.Should().NotBeEmpty()
            .And.AllSatisfy(static t => t.Value!.Name.Should().Be(t.Field.Name));
    }

    [Fact]
    public void CanBeUsedAsDictionaryKey()
    {
        var dictionary = _items.ToDictionary(static x => x, static x => x.Name);
        var values = typeof(AmountUnit).GetFieldValuesOfType<AmountUnit>().ToArray();

        dictionary.Should().ContainKeys(values);
    }
}
