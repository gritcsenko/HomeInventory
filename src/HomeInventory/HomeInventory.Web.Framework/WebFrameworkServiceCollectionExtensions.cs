using FluentValidation.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HomeInventory.Web.Framework;

public static class WebFrameworkServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public OptionsBuilder<TOptions> AddOptionsWithValidator<TOptions>(Action<ValidationStrategy<TOptions>>? validationOptions = null)
            where TOptions : class, IOptions =>
            services
                .AddOptionsWithValidator(TOptions.Section, validationOptions);

        private OptionsBuilder<TOptions> AddOptionsWithValidator<TOptions>(SectionPath configSectionPath, Action<ValidationStrategy<TOptions>>? validationOptions)
            where TOptions : class =>
            services
                .AddOptionsSection<TOptions>(configSectionPath)
                .ValidateWithValidator(validationOptions);

        private OptionsBuilder<TOptions> AddOptionsSection<TOptions>(SectionPath configSectionPath)
            where TOptions : class =>
            services
                .AddOptions<TOptions>()
                .BindConfiguration(configSectionPath);
    }

    extension<TOptions>(OptionsBuilder<TOptions> builder)
        where TOptions : class
    {
        private OptionsBuilder<TOptions> ValidateWithValidator(Action<ValidationStrategy<TOptions>>? validationOptions) =>
            builder
                .ValidateWithFluentOptionsValidator(validationOptions)
                .ValidateOnStart();

        private OptionsBuilder<TOptions> ValidateWithFluentOptionsValidator(Action<ValidationStrategy<TOptions>>? validationOptions)
        {
            var services = builder.Services;
            var name = builder.Name;
            services.AddTransient(sp => FluentOptionsValidator.Create(name, sp.GetValidator<TOptions>(), validationOptions));
            return builder;
        }
    }
}
