using System.Runtime.Serialization;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.Errors;

[DataContract]
public record DuplicateProductError(Product Item) : ConflictError($"Duplicate product {Item.Name}");
