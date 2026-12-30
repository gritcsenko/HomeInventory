using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Modules.Interfaces;

public static class ModuleBuildContextExtensions
{
    extension(IModuleBuildContext context)
    {
        public T GetRequiredService<T>()
            where T : notnull =>
            context.ApplicationBuilder.ApplicationServices.GetRequiredService<T>();
    }
}
