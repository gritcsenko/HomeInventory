namespace HomeInventory.Core;

public abstract record Error(string Message)
{
    public virtual Exception ToException() => new ErrorException(this);
}
