using Range = System.Range;

namespace HomeInventory.Tests.Framework;

public static class VariablesCollectionExtensions
{
    extension(VariablesContainer collection)
    {
        public PropertyValue<T> Get<T>(IIndexedVariable<T> variable) =>
            collection.TryGet(variable)
                .ThrowIfNone(() => new InvalidOperationException($"Failed to get {variable.Name} of type {typeof(T)} at index {variable.Index}"));

        public IEnumerable<T> GetMany<T>(IVariable<T> variable) =>
            collection.GetMany(variable, ..);

        public IEnumerable<T> GetMany<T>(IVariable<T> variable, Range range) =>
            collection.GetAll(variable).ToArray()[range];
    }
}
