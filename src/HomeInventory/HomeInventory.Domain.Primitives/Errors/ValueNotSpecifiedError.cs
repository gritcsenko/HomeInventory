using System.Runtime.Serialization;

namespace HomeInventory.Domain.Primitives.Errors;

[DataContract]
public record ValueNotSpecifiedError() : Error("Value was not specified")
{
    public static readonly Error Instance = new ValueNotSpecifiedError();
}
