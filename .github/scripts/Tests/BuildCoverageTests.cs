using System.Xml.Linq;
using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class BuildCoverageTests
{
    private const string _report = """
        <coverage line-rate="0.89658" branch-rate="0.7399" timestamp="1798538400">
          <packages><package><classes>
            <class><methods><method name="Full" line-rate="1" /><method name="Partial" line-rate="0.1" /></methods></class>
            <class><methods><method name="None" line-rate="0" /></methods></class>
          </classes></package></packages>
        </coverage>
        """;

    [Fact]
    public void Parse_Should_RoundCoverageDown()
    {
        var report = XElement.Parse(_report);

        var actual = BuildCoverage.Parse(report);

        actual.Should().Be(new BuildCoverage(new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero), 89.6, 73.9, 66.6));
    }

    [Theory]
    [InlineData("timestamp")]
    [InlineData("line-rate")]
    [InlineData("branch-rate")]
    public void Parse_Should_NameMissingAttribute(string name)
    {
        var report = XElement.Parse(_report);
        report.SetAttributeValue(name, null);

        var actual = () => BuildCoverage.Parse(report);

        actual.Should().Throw<InvalidDataException>().WithMessage($"*{name}*");
    }
}
