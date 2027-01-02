using Range = System.Range;

namespace HomeInventory.Tests.Framework;

public static class VariablesContainerExtensions
{
    extension(VariablesContainer container)
    {
        public PropertyValue<T> Get<T>(IIndexedVariable<T> variable) =>
            container.TryGet(variable)
                .ThrowIfNone(() => new InvalidOperationException($"Failed to get {variable.Name} of type {typeof(T)} at index {variable.Index}"));

        public IEnumerable<T> GetMany<T>(IVariable<T> variable) =>
            container.GetMany(variable, ..);

        public IEnumerable<T> GetMany<T>(IVariable<T> variable, Range range) =>
            container.GetAll(variable).ToArray()[range];
    }
}
