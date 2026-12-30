using Carter;
using FluentValidation;
using FluentValidation.Internal;
using HomeInventory.Web.Framework.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Web.Framework;

public static class RouteHandlerBuilderExtensions
{
    extension(RouteHandlerBuilder builder)
    {
        public RouteHandlerBuilder WithValidationOf<T>(Action<ValidationStrategy<T>>? options = null)
        {
            var contextFactory = new ValidationContextFactory<T>(options);
            return builder.ProducesProblem(StatusCodes.Status400BadRequest).AddEndpointFilterFactory((routeHandlerContext, next) =>
            {
                var services = routeHandlerContext.ApplicationServices;
                var problemDetailsFactory = services.GetRequiredService<IProblemDetailsFactory>();
                var filter = new ValidationEndpointFilter<T>(contextFactory, problemDetailsFactory);
                return (context) => filter.InvokeAsync(context, next);
            });
        }
    }

    extension(IServiceProvider services)
    {
        public IValidator GetValidator<T>()
        {
            var locator = services.GetRequiredService<IValidatorLocator>();
            var validator = locator.GetValidator<T>();
            return validator;
        }
    }
}
