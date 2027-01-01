using HomeInventory.Application.Framework.Messaging;
using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Application.Commands;

public sealed record PutProductCommand(
    StorageAreaId AreaId,
    Product Product,
    decimal Amount,
    string Unit) : ICommand;
