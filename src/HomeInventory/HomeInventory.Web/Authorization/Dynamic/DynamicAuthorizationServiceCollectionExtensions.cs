using Microsoft.AspNetCore.Builder;

namespace HomeInventory.Web.Authorization.Dynamic;

public static class DynamicAuthorizationServiceCollectionExtensions
{
    extension<TBuilder>(TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        public TBuilder RequireDynamicAuthorization(params IReadOnlyCollection<PermissionType> permissions) =>
            builder
                .RequireAuthorization(AuthorizationPolicyNames.Dynamic)
                .WithMetadata(new PermissionMetadata(permissions));
    }
}
