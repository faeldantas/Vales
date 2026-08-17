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
        // Allow full access if user is Administrator role
        if (context.User.IsInRole(Roles.Administrator))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Check if user has explicit permission claim
        var permissions = context.User.FindAll(c => c.Type == "permission" || c.Type == "Permission");

        if (permissions.Any(p => string.Equals(p.Value, requirement.Permission, StringComparison.OrdinalIgnoreCase)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
