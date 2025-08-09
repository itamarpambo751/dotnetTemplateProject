using Microsoft.AspNetCore.Authorization;

namespace Config.Auth.Policies
{
    public class RoleRequirement(params string[] allowedRoles) : IAuthorizationRequirement
    {
      public IReadOnlyCollection<string> AllowedRoles { get; } = allowedRoles;
    }
}
