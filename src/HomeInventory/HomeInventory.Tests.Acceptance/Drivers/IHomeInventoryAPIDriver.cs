using HomeInventory.Domain.ValueObjects;

namespace HomeInventory.Tests.Acceptance.Drivers;

internal interface IHomeInventoryApiDriver : IApiDriver
{
    IAreaApiDriver Area { get; }

    IAuthenticationApiDriver Authentication { get; }

    IUserManagementApiDriver UserManagement { get; }

    void SetToday(DateOnly today);

    Task AddAreasAsync(IEnumerable<string> names, CancellationToken cancellationToken);

    Task<IEnumerable<ProductAmount>> GetProductsAsync(string areaName, CancellationToken cancellationToken);
}
