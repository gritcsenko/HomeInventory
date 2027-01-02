using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Domain.StorageManagement.Entities;

public class Material(MaterialId id) : Entity<Material, MaterialId>(id)
{
    public required string Name { get; init; }

    public required Amount Amount { get; init; }
}
