using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Infrastructure.Framework;

public interface IDatabaseContext
{
    DbSet<TEntity> GetDbSet<TEntity>()
        where TEntity : class;

    Optional<TEntity> FindTracked<TEntity>(Func<TEntity, bool> condition)
        where TEntity : class;

    TEntity SetValues<TEntity>(TEntity tracked, TEntity values)
        where TEntity : class;
}
