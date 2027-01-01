using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Systems.Persistence;

public abstract class BaseUserRepositoryContractTestsGivenContext<TGiven> : GivenContext<TGiven>
    where TGiven : BaseUserRepositoryContractTestsGivenContext<TGiven>
{
    protected BaseUserRepositoryContractTestsGivenContext(BaseTest test)
        : base(test)
    {
        test.Fixture.CustomizeId<UserId>();
        test.Fixture.CustomizeEmail();
    }

    public TGiven Sut(out IVariable<IUserRepository> sut, out IVariable<IUnitOfWork> unitOfWork)
    {
        var (repository, work) = CreateSut();
        return New(out sut, () => repository)
            .New(out unitOfWork, () => work);
    }

    public TGiven Updated(out IVariable<User> updated, IVariable<User> user) =>
        New(out updated, user, CreateUpdated);

    public TGiven Updated(out IVariable<User[]> updated, IVariable<User[]> users) =>
        New(out updated, users, values => [.. values.Select(CreateUpdated)]);

    public Task QueueAddAsync(IVariable<IUserRepository> sut, IVariable<User> user, CancellationToken cancellationToken) =>
        GetValue(sut).AddAsync(GetValue(user), cancellationToken);

    public Task QueueAddAsync(IVariable<IUserRepository> sut, IVariable<User[]> users, CancellationToken cancellationToken) =>
        GetValue(sut).AddRangeAsync(GetValue(users), cancellationToken);

    public Task QueueUpdateAsync(IVariable<IUserRepository> sut, IVariable<User> user, CancellationToken cancellationToken) =>
        GetValue(sut).UpdateAsync(GetValue(user), cancellationToken);

    public Task QueueDeleteAsync(IVariable<IUserRepository> sut, IVariable<User> user, CancellationToken cancellationToken) =>
        GetValue(sut).DeleteAsync(GetValue(user), cancellationToken);

    public async Task SaveAsync(IVariable<IUserRepository> sut, IVariable<IUnitOfWork> unitOfWork, IVariable<User> user, CancellationToken cancellationToken)
    {
        await QueueAddAsync(sut, user, cancellationToken);
        await GetValue(unitOfWork).SaveChangesAsync(cancellationToken);
    }

    public async Task SaveAsync(IVariable<IUserRepository> sut, IVariable<IUnitOfWork> unitOfWork, IVariable<User[]> users, CancellationToken cancellationToken)
    {
        await QueueAddAsync(sut, users, cancellationToken);
        await GetValue(unitOfWork).SaveChangesAsync(cancellationToken);
    }

    protected abstract (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut();

    private User CreateUpdated(User user) =>
        new(user.Id)
        {
            Email = Create<Email>(),
            PasswordHash = Create<string>(),
        };
}
