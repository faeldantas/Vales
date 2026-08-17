using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Vales.Domain.Constants;

namespace Vales.API.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        // 1. Superuser: Allow full access if user is in Administrator role
        if (context.User.IsInRole(Roles.Administrator) ||
            context.User.HasClaim(ClaimTypes.Role, Roles.Administrator) ||
            context.User.HasClaim("role", Roles.Administrator) ||
            context.User.HasClaim("roles", Roles.Administrator))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // 2. Check if user has the specific permission claim
        var hasPermission = context.User.Claims.Any(c =>
            (string.Equals(c.Type, "permission", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(c.Type, "permissions", StringComparison.OrdinalIgnoreCase)) &&
            string.Equals(c.Value, requirement.Permission, StringComparison.OrdinalIgnoreCase));

        if (hasPermission)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
