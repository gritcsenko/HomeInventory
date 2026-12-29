namespace HomeInventory.Domain.ValueObjects;

public interface IAmountFactory
{
    Result<Amount, Error> Create(decimal value, AmountUnit unit);
}
