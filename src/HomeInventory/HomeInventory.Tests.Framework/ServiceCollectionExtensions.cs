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

        public IServiceCollection AddSubstitute<T>(out T substutute)
            where T : class
        {
            substutute = Substitute.For<T>();
            return services.AddSingleton(substutute);
        }

        public IServiceCollection AddOptions<T>(T options)
            where T : class =>
            services.AddSingleton(Options.Create(options));
    }
}
