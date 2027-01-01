using HomeInventory.Contracts;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal interface IAreaApiDriver
{
    ValueTask<IEnumerable<AreaResponse>> GetAllAsync(string token, CancellationToken cancellationToken);
}
