using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HomeInventory.Tests.Acceptance;

internal static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection ReplaceWithSingleton<TService>(Func<IServiceProvider, TService> factory)
            where TService : class =>
            services.ReplaceWith(factory, ServiceLifetime.Singleton);

        public IServiceCollection ReplaceWithScoped<TService>(Func<IServiceProvider, TService> factory)
            where TService : class =>
            services.ReplaceWith(factory, ServiceLifetime.Scoped);

        public IServiceCollection ReplaceWith<TService>(Func<IServiceProvider, TService> factory, ServiceLifetime lifetime)
            where TService : class =>
            services.Replace(new(typeof(TService), factory, lifetime));
    }
}
