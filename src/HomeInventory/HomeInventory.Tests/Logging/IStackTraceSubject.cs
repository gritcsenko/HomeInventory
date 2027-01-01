namespace HomeInventory.Tests.Logging;

internal interface IStackTraceSubject<in T>
{
    void Lambda(T value);
}
