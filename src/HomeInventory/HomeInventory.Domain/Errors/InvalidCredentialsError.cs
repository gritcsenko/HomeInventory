using System.Runtime.Serialization;

namespace HomeInventory.Domain.Errors;

[DataContract]
public record InvalidCredentialsError() : Error("Invalid credentials")
{
    public static readonly Error Instance = new InvalidCredentialsError();
}
