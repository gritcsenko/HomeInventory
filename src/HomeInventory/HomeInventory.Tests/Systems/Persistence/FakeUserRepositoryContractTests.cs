using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Persistence;


namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class FakeUserRepositoryContractTests() : BaseUserRepositoryContractTests(static _ => CreateSut())
{
    private static (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut()
    {
        var repository = new FakeUserRepository();
        return (repository, repository);
    }
}
