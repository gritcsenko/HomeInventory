using System.Globalization;
using System.Reflection;
using Xunit.v3;

namespace HomeInventory.Tests.Framework.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class InvariantCultureAttribute : BeforeAfterTestAttribute
{
    private CultureInfo _originalCulture = CultureInfo.InvariantCulture;

    public override void Before(MethodInfo methodUnderTest, IXunitTest test)
    {
        _originalCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
    }

    public override void After(MethodInfo methodUnderTest, IXunitTest test) => Thread.CurrentThread.CurrentCulture = _originalCulture;
}
