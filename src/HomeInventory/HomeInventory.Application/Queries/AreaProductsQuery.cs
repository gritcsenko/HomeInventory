using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Application.Queries;

public sealed record AreaProductsQuery(StorageAreaId AreaId) : IQuery<AreaProductsResult>;
