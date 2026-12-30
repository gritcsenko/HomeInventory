using System.Reflection;
using HomeInventory.Tests.Framework.Attributes;
using Xunit.Sdk;
using Xunit.v3;

namespace HomeInventory.Tests.Framework;

internal class PriorityTestOrderer : ITestCaseOrderer
{
    public IReadOnlyCollection<TTestCase> OrderTestCases<TTestCase>(IReadOnlyCollection<TTestCase> testCases)
        where TTestCase : ITestCase =>
        [.. testCases.OrderBy(static testCase => ((IXunitTestCase)testCase).GetPriority())];
}

file static class Extensions
{
    private const int _defaultPriority = 0;

    extension(IXunitTestCase testCase)
    {
        public int GetPriority(int defaultPriority = _defaultPriority)
        {
            var attribute = testCase.TestMethod.Method.GetCustomAttribute<TestPriorityAttribute>();
            return attribute?.Priority ?? defaultPriority;
        }
    }
}
