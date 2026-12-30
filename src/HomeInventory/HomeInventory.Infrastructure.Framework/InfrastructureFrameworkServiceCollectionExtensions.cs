using HomeInventory.Domain.Primitives;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Infrastructure.Framework;

public static class InfrastructureFrameworkServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRepository<TEntity, TRepository, TRepositoryImplementation>()
            where TEntity : class, IEntity<TEntity>
            where TRepository : class, IRepository<TEntity>
            where TRepositoryImplementation : class, TRepository =>
            services
                .AddScoped<TRepository, TRepositoryImplementation>()
                .AddScoped<IRepository<TEntity>>(static sp => sp.GetRequiredService<TRepository>())
                .AddScoped<IReadOnlyRepository<TEntity>>(static sp => sp.GetRequiredService<IRepository<TEntity>>());
    }
}
