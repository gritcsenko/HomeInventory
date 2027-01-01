using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Infrastructure.Services;
using HomeInventory.Infrastructure.UserManagement;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class UserRepositoryContractTests() : BaseUserRepositoryContractTests<UserRepositoryContractTestsGivenContext>(static t => new(t))
{
}

public sealed class UserRepositoryContractTestsGivenContext(BaseTest test) : BaseUserRepositoryContractTestsGivenContext<UserRepositoryContractTestsGivenContext>(test)
{
    protected override (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut() =>
        (new UserRepository(Context, SpecificationEvaluator.Default, new EventsPersistenceService(Context), new(DateTime)), Context);
}
