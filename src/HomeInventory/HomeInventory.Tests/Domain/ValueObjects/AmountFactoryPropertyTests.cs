using FsCheck;
using FsCheck.Xunit;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Domain.ValueObjects;

[UnitTest]
public class AmountFactoryPropertyTests : BaseTest
{
    [Property]
    public void Create_Should_KeepValue_When_ValueIsNotNegative(decimal value)
    {
        var expected = Math.Abs(value);
        var sut = CreateSut();

        var result = sut.Create(expected, AmountUnit.Gallon);

        ((Amount)result).Value.Should().Be(expected);
    }

    [Property]
    public void Create_Should_ReturnError_When_VolumeIsNegative(PositiveInt value)
    {
        var sut = CreateSut();

        var result = sut.Create(-value.Get, AmountUnit.Gallon);

        result.IsFail.Should().BeTrue();
    }

    [Property]
    public void Create_Should_KeepValue_When_UnitIsCelsius(decimal value)
    {
        var sut = CreateSut();

        var result = sut.Create(value, AmountUnit.Celsius);

        ((Amount)result).Value.Should().Be(value);
    }

    [Property]
    public void Create_Should_KeepValue_When_PieceIsWhole(NonNegativeInt value)
    {
        var sut = CreateSut();

        var result = sut.Create(value.Get, AmountUnit.Piece);

        ((Amount)result).Value.Should().Be(value.Get);
    }

    [Property]
    public void Create_Should_ReturnError_When_PieceIsFractional(NonNegativeInt value)
    {
        var sut = CreateSut();

        var result = sut.Create(value.Get + 0.5m, AmountUnit.Piece);

        result.IsFail.Should().BeTrue();
    }

    private static AmountFactory CreateSut() => new();
}
