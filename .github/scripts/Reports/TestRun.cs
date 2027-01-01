using System.Xml.Linq;

namespace HomeInventory.Scripts.Reports;

/// <summary>The outcomes of all tests in one run.</summary>
public sealed record TestRun(string Name, IEnumerable<TestOutcome> Outcomes)
{
    /// <param name="name">Tells the run from the others.</param>
    /// <param name="reports">The root elements of the TRX reports, one for each test project.</param>
    public static TestRun Parse(string name, IEnumerable<XElement> reports)
    {
        var outcomes = reports.SelectMany(ParseReport).ToArray();
        return outcomes is []
            ? throw new InvalidDataException($"The run {name} has no test results.")
            : new(name, outcomes);
    }

    private static IEnumerable<TestOutcome> ParseReport(XElement report) =>
        from result in report.Descendants(report.Name.Namespace + "UnitTestResult")
        select new TestOutcome(result.GetAttribute("testName").Value, result.GetAttribute("outcome").Value);
}
