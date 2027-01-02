using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Domain.StorageManagement.ValueObjects;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Application.StorageManagement.Interfaces.Commands;

public sealed record PutProductCommand(
    StorageAreaId AreaId,
    Product Product,
    decimal Amount,
    string Unit) : ICommand;
