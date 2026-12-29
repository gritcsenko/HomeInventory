namespace HomeInventory.Tests.Framework;

public record TestDummyError(string Message) : Error(Message)
{
    public static Error Fail { get; } = new TestDummyError("Fail");
}
