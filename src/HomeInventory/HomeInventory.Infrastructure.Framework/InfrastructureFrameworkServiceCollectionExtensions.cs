using HomeInventory.Domain.Primitives;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Infrastructure.Framework;

public static class InfrastructureFrameworkServiceCollectionExtensions
{
    public static IServiceCollection AddOutboxEvent<TEvent>(this IServiceCollection services)
        where TEvent : class, IDomainEvent =>
        services.AddSingleton<IJsonDerivedTypeInfo>(static _ => new DomainEventJsonTypeInfo(typeof(TEvent)));
}
