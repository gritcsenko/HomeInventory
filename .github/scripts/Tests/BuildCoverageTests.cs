using System.Xml.Linq;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class BuildCoverageTests
{
    [Fact]
    public void Parse_Should_RoundCoverageDown()
    {
        var report = XElement.Parse("""<coverage line-rate="0.89658" branch-rate="0.7399" timestamp="1798538400" />""");

        var actual = BuildCoverage.Parse(report);

        actual.Should().Be(new BuildCoverage(new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero), 89.6, 73.9));
    }

    [Theory]
    [InlineData("timestamp")]
    [InlineData("line-rate")]
    [InlineData("branch-rate")]
    public void Parse_Should_NameMissingAttribute(string name)
    {
        var report = XElement.Parse("""<coverage line-rate="0.89658" branch-rate="0.7399" timestamp="1798538400" />""");
        report.SetAttributeValue(name, null);

        var actual = () => BuildCoverage.Parse(report);

        actual.Should().Throw<InvalidDataException>().WithMessage($"*{name}*");
    }
}
