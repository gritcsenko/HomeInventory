using HomeInventory.Domain.Primitives;
using HomeInventory.Infrastructure.Persistence;

namespace HomeInventory.Tests.Systems.Persistence;

public abstract class BaseDatabaseContextTestGivenContext<TGiven> : GivenContext<TGiven>
    where TGiven : BaseDatabaseContextTestGivenContext<TGiven>
{
    private readonly Lazy<DatabaseContext> _lazyContext;

    protected BaseDatabaseContextTestGivenContext(BaseTest test)
        : base(test)
    {
        _lazyContext = new(() => DbContextFactory.Default.CreateInMemory<DatabaseContext>(DateTime));
        test.AddAsyncDisposable(_lazyContext.ToDisposable().ToAsyncDisposable());
    }

    private protected DatabaseContext Context => _lazyContext.Value;

    internal TGiven Database(out IVariable<DatabaseContext> database) => New(out database, () => Context);

    public async Task SaveAsync<TRepository, TUnitOfWork, TEntity>(IVariable<TRepository> repository, IVariable<TUnitOfWork> unitOfWork, IVariable<TEntity> entity)
        where TRepository : IRepository<TEntity>
        where TUnitOfWork : IUnitOfWork
        where TEntity : class, IEntity<TEntity>
    {
        await AddAsync(repository, entity);
        await GetValue(unitOfWork).SaveChangesAsync(Cancellation.Token);
    }

    public async Task SaveAsync<TRepository, TUnitOfWork, TEntity>(IVariable<TRepository> repository, IVariable<TUnitOfWork> unitOfWork, IVariable<TEntity[]> entities)
        where TRepository : IRepository<TEntity>
        where TUnitOfWork : IUnitOfWork
        where TEntity : class, IEntity<TEntity>
    {
        await AddAsync(repository, entities);
        await GetValue(unitOfWork).SaveChangesAsync(Cancellation.Token);
    }

    public async Task SaveAsync<TModel>(IVariable<TModel> model)
        where TModel : class
    {
        Context.Set<TModel>().AddRange(Variables.GetMany(model));
        await Context.SaveChangesAsync(Cancellation.Token);
    }

    public Task AddAsync<TRepository, TEntity>(IVariable<TRepository> repository, IVariable<TEntity> entity)
        where TRepository : IRepository<TEntity>
        where TEntity : class, IEntity<TEntity> =>
        GetValue(repository).AddAsync(GetValue(entity), Cancellation.Token);

    public Task AddAsync<TRepository, TEntity>(IVariable<TRepository> repository, IVariable<TEntity[]> entities)
        where TRepository : IRepository<TEntity>
        where TEntity : class, IEntity<TEntity> =>
        GetValue(repository).AddRangeAsync(GetValue(entities), Cancellation.Token);
}
