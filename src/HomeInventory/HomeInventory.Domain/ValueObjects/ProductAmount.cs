using HomeInventory.Domain.Primitives;

namespace HomeInventory.Domain.ValueObjects;

public sealed class ProductAmount(Product product, Amount amount) : ValueObject<ProductAmount>(product, amount)
{
    public Product Product => GetComponent<Product>(0);

    public Amount Amount => GetComponent<Amount>(1);
}
