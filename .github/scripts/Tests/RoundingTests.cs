using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class RoundingTests
{
    [Theory]
    [InlineData(0.9996, 99.9)]
    [InlineData(0.58, 58)]
    [InlineData(1.0 / 3, 33.3)]
    public void ToPercent_Should_RoundDownToOneDecimalPlace(double rate, double expected)
    {
        var actual = rate.ToPercent();

        actual.Should().Be(expected);
    }
}
