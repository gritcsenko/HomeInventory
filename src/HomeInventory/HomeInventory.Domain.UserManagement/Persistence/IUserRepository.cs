using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Domain.UserManagement.Persistence;

public interface IUserRepository
{
    Task AddAsync(User user, CancellationToken cancellationToken = default);

    Task<bool> IsUserHasEmailAsync(Email email, CancellationToken cancellationToken = default);

    Task<Optional<User>> FindFirstByEmailUserOptionalAsync(Email email, CancellationToken cancellationToken = default);

    Task<bool> HasPermissionAsync(UserId userId, string permission, CancellationToken cancellationToken = default);
}
