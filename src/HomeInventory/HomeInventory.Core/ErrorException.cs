using System.Diagnostics.CodeAnalysis;

namespace HomeInventory.Core;

[SuppressMessage("Design", "CA1032:Implement standard exception constructors", Justification = "Specialized exception")]
public class ErrorException(Error error) : Exception(error.Message)
{
    public Error Error { get; } = error;
}
