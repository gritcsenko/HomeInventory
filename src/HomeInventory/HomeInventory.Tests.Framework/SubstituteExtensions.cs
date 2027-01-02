namespace HomeInventory.Tests.Framework;

public static class SubstituteExtensions
{
    [AssertionMethod]
    public static void ReceivedNoCalls<T>(this T substitute)
        where T : class =>
        substitute.ReceivedCalls().Should().BeEmpty();
}
