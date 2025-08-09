using Config.Auth.Policies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Config.Auth.Handlers
{
    public class RoleAuthorizationHandler : AuthorizationHandler<RoleRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RoleRequirement requirement)
        {
            var userRoles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value);

            if (userRoles.Any(role => requirement.AllowedRoles.Contains(role)))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
