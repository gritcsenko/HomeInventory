using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Services;
using HomeInventory.Infrastructure.UserManagement;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class UserRepositoryContractTests() : BaseUserRepositoryContractTests(static t => ((UserRepositoryContractTests)t).CreateSut())
{
    private (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut()
    {
        var context = DbContextFactory.Default.CreateInMemory<DatabaseContext>(DateTime);
        AddAsyncDisposable(context);
        return (new UserRepository(context, SpecificationEvaluator.Default, new EventsPersistenceService(context), new(DateTime)), context);
    }
}
