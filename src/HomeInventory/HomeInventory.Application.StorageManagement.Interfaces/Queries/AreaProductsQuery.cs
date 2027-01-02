using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Domain.StorageManagement.ValueObjects;

namespace HomeInventory.Application.StorageManagement.Interfaces.Queries;

public sealed record AreaProductsQuery(StorageAreaId AreaId) : IQuery<AreaProductsResult>;
