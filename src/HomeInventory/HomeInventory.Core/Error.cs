using System.Runtime.Serialization;

namespace HomeInventory.Core;

[DataContract]
public abstract record Error([property: DataMember] string Message)
{
    [DataMember]
    public virtual string Type => GetType().Name;

    public virtual Exception ToException() => new ErrorException(this);
}
