namespace HomeInventory.Domain.Primitives;

public interface IObjectBuilder<TObject>
    where TObject : notnull
{
    Result<TObject, Error> Build();
}
