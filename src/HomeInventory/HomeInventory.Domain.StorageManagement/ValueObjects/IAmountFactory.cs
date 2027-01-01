namespace HomeInventory.Domain.StorageManagement.ValueObjects;

public interface IAmountFactory
{
    Result<Amount> Create(decimal value, AmountUnit unit);
}
