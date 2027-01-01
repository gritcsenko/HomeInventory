using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Framework;

public sealed class FakeUserRepository : IUserRepository, IUnitOfWork
{
    private readonly Queue<User> _added = [];
    private readonly Dictionary<UserId, User> _users = [];

    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _added.Enqueue(user);
        return Task.CompletedTask;
    }

    public IAsyncEnumerable<User> GetAllAsync() =>
        _users.Values.ToAsyncEnumerable();

    public Task<bool> IsUserHasEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Values.Any(u => u.Email == email));

    public Task<Optional<User>> FindFirstByEmailUserOptionalAsync(Email email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Values.Where(u => u.Email == email).ToOptional());

    public Task<bool> HasPermissionAsync(UserId userId, string permission, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.ContainsKey(userId));

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var count = _added.Count;
        while (_added.TryDequeue(out var user))
        {
            _users.Add(user.Id, user);
        }

        return Task.FromResult(count);
    }
}
