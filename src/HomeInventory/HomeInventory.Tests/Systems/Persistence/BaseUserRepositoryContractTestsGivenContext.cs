using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Systems.Persistence;

public abstract class BaseUserRepositoryContractTestsGivenContext<TGiven> : BaseDatabaseContextTestGivenContext<TGiven>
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

    public Task UpdateAsync(IVariable<IUserRepository> sut, IVariable<User> user) =>
        GetValue(sut).UpdateAsync(GetValue(user), Cancellation.Token);

    public Task DeleteAsync(IVariable<IUserRepository> sut, IVariable<User> user) =>
        GetValue(sut).DeleteAsync(GetValue(user), Cancellation.Token);

    protected abstract (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut();

    private User CreateUpdated(User user) =>
        new(user.Id)
        {
            Email = Create<Email>(),
            PasswordHash = Create<string>(),
        };
}
