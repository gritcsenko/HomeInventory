using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Web.ErrorHandling.Interfaces;

namespace HomeInventory.Web.ErrorHandling;

internal class CorrelationIdContainer(IIdSupplier<Ulid> supplier) : ICorrelationIdContainer
{
    private readonly IIdSupplier<Ulid> _supplier = supplier;

    public string CorrelationId { get; private set; } = CreateNewId(supplier);

    public void GenerateNew() => SetExisting(CreateNewId(_supplier));

    public void SetExisting(string id) => CorrelationId = id;

    private static string CreateNewId(IIdSupplier<Ulid> supplier) => supplier.Supply().ToString();
}
