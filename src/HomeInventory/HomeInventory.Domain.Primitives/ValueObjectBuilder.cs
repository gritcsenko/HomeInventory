using HomeInventory.Domain.Primitives.Errors;

namespace HomeInventory.Domain.Primitives;

public abstract class ValueObjectBuilder<TSelf, TObject, TValue> : IValueObjectBuilder<TSelf, TObject, TValue>
    where TSelf : ValueObjectBuilder<TSelf, TObject, TValue>
    where TObject : IValueObject<TObject>
    where TValue : notnull
{
    private Optional<TValue> _value = None.Default;

    public TSelf WithValue(TValue value)
    {
        _value = value;
        return (TSelf)this;
    }

    public Result<TObject> Build() =>
        _value
            .Select(Validate)
            .Select(validation => validation.Select(ToObject))
            .IfNone(ValueNotSpecifiedError.Instance);

    public void Reset() =>
        _value = None.Default;

    protected abstract TObject ToObject(TValue value);

    protected virtual Result<TValue> Validate(TValue? value) =>
        value is null ? ValueNotSpecifiedError.Instance : value;
}
