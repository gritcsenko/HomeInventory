using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Framework.Assertions;

internal static class ServiceDescriptorExtensions
{
    extension(ServiceDescriptor descriptor)
    {
        public object? GetInstance(IServiceProvider provider) =>
            descriptor switch
            {
                { ImplementationType: { } type } => ActivatorUtilities.CreateInstance(provider, type),
                { ImplementationFactory: { } factory } => factory(provider),
                _ => descriptor.ImplementationInstance,
            };
    }
}
