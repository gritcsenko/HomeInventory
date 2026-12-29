namespace HomeInventory.Tests.Framework;

public record TestDummyError(string Message) : Error(Message);
