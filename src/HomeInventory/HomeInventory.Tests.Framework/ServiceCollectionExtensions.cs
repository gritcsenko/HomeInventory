using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HomeInventory.Tests.Framework;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddSubstitute<T>()
            where T : class =>
            services.AddSubstitute<T>(out var _);

        public IServiceCollection AddSubstitute<T>(out T substitute)
            where T : class
        {
            substitute = Substitute.For<T>();
            return services.AddSingleton(substitute);
        }

        public IServiceCollection AddOptions<T>(T options)
            where T : class =>
            services.AddSingleton(Options.Create(options));
    }
}
