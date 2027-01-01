using System.Runtime.Serialization;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Domain.StorageManagement.Errors;

[DataContract]
public record DuplicateProductError(Product Item) : ConflictError($"Duplicate product {Item.Name}");
