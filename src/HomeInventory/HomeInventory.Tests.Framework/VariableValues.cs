namespace HomeInventory.Tests.Framework;

public sealed class VariableValues<T> : IVariableValues
{
    private readonly List<PropertyValue<T>> _values = [];

    public int Count => _values.Count;

    public void Add(Func<T> createValueFunc) => AddCore(createValueFunc());

    public async Task AddAsync(Func<Task<T>> createValueFunc) => AddCore(await createValueFunc());

    public Optional<PropertyValue<T>> TrySet(int index, Func<T> createValueFunc)
    {
        if (index < 0 || index >= _values.Count)
        {
            return None.Default;
        }

        return _values[index] = createValueFunc();
    }

    public Optional<PropertyValue<T>> TryGet(int index) =>
        index < 0 || index >= _values.Count
            ? None.Default
            : _values[index];

    public Optional<PropertyValue<T>> TryGetOrAdd(int index, Func<T> createValueFunc) =>
        index < 0 || index > _values.Count
            ? None.Default
            : GetOrAdd(index, createValueFunc);

    public IEnumerable<T> Values() => _values.Select(static x => x.Value);

    private PropertyValue<T> GetOrAdd(int index, Func<T> createValueFunc) =>
        index == _values.Count
            ? AddCore(createValueFunc())
            : _values[index];

    private PropertyValue<T> AddCore(T value)
    {
        _values.Add(value);
        return value;
    }
}
