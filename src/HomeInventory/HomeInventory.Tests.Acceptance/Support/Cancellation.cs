using Xunit;

namespace HomeInventory.Tests.Acceptance.Support;

internal static class Cancellation
{
    public static CancellationToken Token => TestContext.Current.CancellationToken;
}
