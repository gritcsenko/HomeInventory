using Xunit.v3;

namespace HomeInventory.Tests.Framework.Attributes;

/// <summary>
/// Applies a category trait to a test.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="CategoryTraitAttribute"/> class.
/// </remarks>
/// <param name="category">The category of the test (e.g. Unit or Integration)</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public abstract class CategoryTraitAttribute(string category) : Attribute, ITraitAttribute
{
    /// <summary>
    /// Gets the value of the Category trait.
    /// </summary>
    public string Category { get; } = category;

    /// <summary>
    /// Gets the trait values from the Category attribute.
    /// </summary>
    /// <returns>
    /// The trait values.
    /// </returns>
    public IReadOnlyCollection<KeyValuePair<string, string>> GetTraits() => [new("Category", Category)];
}
