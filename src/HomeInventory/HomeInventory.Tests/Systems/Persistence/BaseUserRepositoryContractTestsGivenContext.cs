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

    public async Task SaveAsync(IVariable<IUserRepository> sut, IVariable<IUnitOfWork> unitOfWork, IVariable<User> user)
    {
        await AddAsync(sut, user);
        await GetValue(unitOfWork).SaveChangesAsync(Cancellation.Token);
    }

    public async Task AddAsync(IVariable<IUserRepository> sut, IVariable<User> user)
    {
        var repository = GetValue(sut);
        foreach (var value in Variables.GetMany(user))
        {
            await repository.AddAsync(value, Cancellation.Token);
        }
    }

    protected abstract (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut();
}
