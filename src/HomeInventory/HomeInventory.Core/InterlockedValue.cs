namespace HomeInventory.Core;

public sealed class InterlockedValue<T>(T? initialValue = null)
    where T : class
{
    private T? _value = initialValue;

    public bool HasValue => _value is not null;

    public bool TrySet(T value) => Interlocked.CompareExchange(ref _value, value, null) == null;

    public Optional<T> TakeOrNone()
    {
        var value = _value;
        if (value is not null && Interlocked.CompareExchange(ref _value, null, value) == value)
        {
            return value;
        }

        return None.Default;
    }
}
