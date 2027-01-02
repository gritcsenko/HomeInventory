using System.Globalization;
using System.Security.Claims;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Web.Authorization.Dynamic;

public class DynamicAuthorizationHandler : AuthorizationHandler<DynamicPermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, DynamicPermissionRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext)
        {
            Fail("Context has invalid resource");
            return;
        }

        if (httpContext.GetEndpoint() is not { } endpoint)
        {
            Fail("HTTP context has no endpoint");
            return;
        }

        if (context.User.FindFirstValue(ClaimTypes.NameIdentifier) is not { } idText)
        {
            Fail($"User has no {ClaimTypes.NameIdentifier} claim");
            return;
        }

        if (!Ulid.TryParse(idText, CultureInfo.InvariantCulture, out var id))
        {
            Fail($"User has {ClaimTypes.NameIdentifier} = '{idText}' with unknown format");
            return;
        }

        var result = UserId.Converter.TryConvert(id);
        _ = await result
            .MatchAsync(async userId =>
            {
                using var scope = httpContext.RequestServices.CreateScope();
                var provider = scope.ServiceProvider;
                var repository = provider.GetRequiredService<IUserRepository>();

                var permissions = requirement.GetPermissions(endpoint).ToAsyncEnumerable();
                var hasPermission = await permissions.AnyAsync(async (p, ct) => await repository.HasPermissionAsync(userId, p.ToString(), ct), httpContext.RequestAborted);
                if (hasPermission)
                {
                    context.Succeed(requirement);
                    return None.Default;
                }

                Fail("User has no permission");
                return None.Default;
            },
            errors =>
            {
                Fail(errors.Message);
                return None.Default;
            });

        void Fail(string reason) => context.Fail(new(this, reason));
    }
}
