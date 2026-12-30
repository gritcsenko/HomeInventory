using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class CoverageCountTests
{
    [Theory]
    [InlineData(6, 10, true)]
    [InlineData(5999, 10000, false)]
    [InlineData(0, 0, false)]
    public void Reaches_Should_CompareExactRateWithLimit(int covered, int total, bool expected)
    {
        var sut = new CoverageCount(covered, total);

        var actual = sut.Reaches(60);

        actual.Should().Be(expected);
    }
}
