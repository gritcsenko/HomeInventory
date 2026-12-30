using System.Runtime.Serialization;

namespace HomeInventory.Domain.Primitives.Errors;

[DataContract]
public record ConflictError(string Message) : Error(Message);
