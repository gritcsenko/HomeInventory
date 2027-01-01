using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Services;
using HomeInventory.Infrastructure.UserManagement;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public sealed class UserRepositoryContractTests() : BaseUserRepositoryContractTests<UserRepositoryContractTestsGivenContext>(static t => new(t))
{
}

public sealed class UserRepositoryContractTestsGivenContext : BaseUserRepositoryContractTestsGivenContext<UserRepositoryContractTestsGivenContext>
{
    private readonly TimeProvider _timeProvider = new FixedTimeProvider(TimeProvider.System);
    private readonly DatabaseContext _context;

    public UserRepositoryContractTestsGivenContext(BaseTest test)
        : base(test)
    {
        _context = DbContextFactory.Default.CreateInMemory<DatabaseContext>(_timeProvider);
        test.AddAsyncDisposable(_context);
    }

    protected override (IUserRepository Repository, IUnitOfWork UnitOfWork) CreateSut() =>
        (new UserRepository(_context, SpecificationEvaluator.Default, new EventsPersistenceService(_context), new(_timeProvider)), _context);
}
