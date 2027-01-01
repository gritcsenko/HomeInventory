using HomeInventory.Domain.Primitives;

namespace HomeInventory.Domain.StorageManagement.ValueObjects;

public sealed class Product(string name) : ValueObject<Product>(name)
{
    public string Name => GetComponent<string>(0);
}
