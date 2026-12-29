using System.Runtime.Serialization;

namespace HomeInventory.Core;

[DataContract]
public record ValidationError(string Message, object? Value) : Error(Message)
{
    public override Exception ToException() => new ValidationException(this);
}
