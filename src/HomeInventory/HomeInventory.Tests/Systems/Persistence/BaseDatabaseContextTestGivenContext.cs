using HomeInventory.Infrastructure.Persistence;

namespace HomeInventory.Tests.Systems.Persistence;

public abstract class BaseDatabaseContextTestGivenContext<TGiven> : GivenContext<TGiven>
    where TGiven : BaseDatabaseContextTestGivenContext<TGiven>
{
    protected BaseDatabaseContextTestGivenContext(BaseTest test)
        : base(test)
    {
        Context = DbContextFactory.Default.CreateInMemory<DatabaseContext>(TimeProvider);
        test.AddAsyncDisposable(Context);
    }

    protected TimeProvider TimeProvider { get; } = new FixedTimeProvider(TimeProvider.System);

    private protected DatabaseContext Context { get; }

    internal TGiven Database(out IVariable<DatabaseContext> database) => New(out database, () => Context);

    public async Task SaveAsync<TModel>(IVariable<TModel> model, CancellationToken cancellationToken)
        where TModel : class
    {
        Context.Set<TModel>().AddRange(Variables.GetMany(model));
        await Context.SaveChangesAsync(cancellationToken);
    }
}
