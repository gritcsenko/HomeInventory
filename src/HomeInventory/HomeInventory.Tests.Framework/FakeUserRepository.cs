using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Framework;

public sealed class FakeUserRepository : IUserRepository, IUnitOfWork
{
    private readonly Queue<Action> _changes = [];
    private readonly Dictionary<UserId, User> _users = [];

    public Task AddAsync(User entity, CancellationToken cancellationToken = default) =>
        AddRangeAsync([entity], cancellationToken);

    public Task AddRangeAsync(IEnumerable<User> entities, CancellationToken cancellationToken = default) =>
        EnqueueAsync(entities, Add);

    public Task UpdateAsync(User entity, CancellationToken cancellationToken = default) =>
        UpdateRangeAsync([entity], cancellationToken);

    public Task UpdateRangeAsync(IEnumerable<User> entities, CancellationToken cancellationToken = default) =>
        EnqueueAsync(entities, Update);

    public Task DeleteAsync(User entity, CancellationToken cancellationToken = default) =>
        DeleteRangeAsync([entity], cancellationToken);

    public Task DeleteRangeAsync(IEnumerable<User> entities, CancellationToken cancellationToken = default) =>
        EnqueueAsync(entities, Delete);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Count);

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Count > 0);

    public IAsyncEnumerable<User> GetAllAsync(CancellationToken cancellationToken = default) =>
        _users.Values.ToAsyncEnumerable();

    public Task<bool> IsUserHasEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Values.Any(u => u.Email == email));

    public Task<Optional<User>> FindFirstByEmailUserOptionalAsync(Email email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Values.Where(u => u.Email == email).ToOptional());

    public Task<bool> HasPermissionAsync(UserId userId, string permission, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.ContainsKey(userId));

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var count = _changes.Count;
        while (_changes.TryDequeue(out var change))
        {
            change();
        }

        return Task.FromResult(count);
    }

    private Task EnqueueAsync(IEnumerable<User> entities, Action<User> change)
    {
        foreach (var entity in entities)
        {
            _changes.Enqueue(() => change(entity));
        }

        return Task.CompletedTask;
    }

    private void Add(User user) => _users.Add(user.Id, user);

    private void Update(User user)
    {
        Delete(user);
        Add(user);
    }

    private void Delete(User user)
    {
        if (!_users.Remove(user.Id))
        {
            throw new DbUpdateConcurrencyException($"User {user.Id} is not saved");
        }
    }
}
