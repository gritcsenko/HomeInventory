using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Persistence;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class FakeUserRepositoryContractTests() : BaseUserRepositoryContractTests<FakeUserRepositoryContractTestsGivenContext>(static t => new(t))
{
}

public sealed class FakeUserRepositoryContractTestsGivenContext(BaseTest test) : BaseUserRepositoryContractTestsGivenContext<FakeUserRepositoryContractTestsGivenContext>(test)
{
    protected override (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut()
    {
        var repository = new FakeUserRepository();
        return (repository, repository);
    }
}
