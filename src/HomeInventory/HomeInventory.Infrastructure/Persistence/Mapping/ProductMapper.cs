using HomeInventory.Domain.Entities;
using HomeInventory.Infrastructure.Persistence.Models;
using Riok.Mapperly.Abstractions;

namespace HomeInventory.Infrastructure.Persistence.Mapping;

[Mapper]
internal sealed partial class ProductMapper
{
    public partial ProductModel ToPersistent(Product entity);

    public partial Product FromPersistent(ProductModel model);
}
