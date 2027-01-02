using HomeInventory.Domain.Primitives;
using HomeInventory.Infrastructure.Framework.Models.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Infrastructure.Framework;

public static class InfrastructureFrameworkServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddOutboxSupportFor<TEvent>()
            where TEvent : class, IDomainEvent =>
            services.AddSingleton<IJsonDerivedTypeInfo>(static _ => new DomainEventJsonTypeInfo(typeof(TEvent)));

        public IServiceCollection AddDatabaseConfigurationApplier<TApplier>()
            where TApplier : class, IDatabaseConfigurationApplier =>
            services.AddScoped<IDatabaseConfigurationApplier, TApplier>();
    }
}
