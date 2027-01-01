using HomeInventory.Infrastructure.Framework;

namespace HomeInventory.Tests.Systems.Persistence;

public abstract class BaseRepositoryTestGivenContext<TGiven>(BaseTest test) : BaseDatabaseContextTestGivenContext<TGiven>(test)
    where TGiven : BaseRepositoryTestGivenContext<TGiven>
{
    protected IEventsPersistenceService PersistenceService { get; } = Substitute.For<IEventsPersistenceService>();
}
