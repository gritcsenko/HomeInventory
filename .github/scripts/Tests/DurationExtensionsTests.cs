using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class DurationExtensionsTests
{
    [Theory]
    [InlineData(30, "0m 30s")]
    [InlineData(90.5, "1m 31s")]
    [InlineData(3599.4, "59m 59s")]
    [InlineData(3599.5, "1h 0m")]
    [InlineData(3930, "1h 6m")]
    [InlineData(86_369, "23h 59m")]
    [InlineData(86_370, "1d 0h")]
    [InlineData(183_600, "2d 3h")]
    public void Format_Should_ShowTwoLargestUnits(double seconds, string expected)
    {
        var duration = TimeSpan.FromSeconds(seconds);

        var actual = duration.Format();

        actual.Should().Be(expected);
    }
}
