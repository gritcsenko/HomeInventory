using System.Runtime.Serialization;

namespace HomeInventory.Core;

[DataContract]
public abstract record Error(string Message)
{
    public virtual Exception ToException() => new ErrorException(this);
}
