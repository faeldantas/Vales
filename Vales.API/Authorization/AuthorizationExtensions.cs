using Microsoft.AspNetCore.Authorization;
using Vales.Domain.Constants;

namespace Vales.API.Authorization;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddValesAuthorization(this IServiceCollection services)
    {
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddAuthorization(options =>
        {
            foreach (var permission in Permissions.All)
            {
                options.AddPolicy(permission, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.Requirements.Add(new PermissionRequirement(permission));
                });
            }
        });

        return services;
    }
}
