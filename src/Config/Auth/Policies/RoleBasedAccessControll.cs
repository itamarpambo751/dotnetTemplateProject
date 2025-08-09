using Config.Auth.Handlers;
using Domain.Constants;
using Domain.Consts;
using Microsoft.AspNetCore.Authorization;

namespace Config.Auth.Policies
{
    public static class RoleBasedAccessControll
    {
        public static void AddPolicies(IServiceCollection services)
        {
            AuthorizationBuilder authBuilder = services.AddAuthorizationBuilder();

            authBuilder.AddPolicy(PolicyNames.AdminOnly, policy =>
                policy.Requirements.Add(new RoleRequirement(RolesNames.Admin)));

            authBuilder.AddPolicy(PolicyNames.PatientOnly, policy =>
                policy.Requirements.Add(new RoleRequirement(RolesNames.Patient)));

            authBuilder.AddPolicy(PolicyNames.ProfessionalOnly, policy =>
                policy.Requirements.Add(new RoleRequirement(RolesNames.Professional)));

            authBuilder.AddPolicy(PolicyNames.AdminOrPatient, policy =>
                policy.Requirements.Add(new RoleRequirement(RolesNames.Admin, RolesNames.Patient)));

            authBuilder.AddPolicy(PolicyNames.AdminOrProfessional, policy =>
                policy.Requirements.Add(new RoleRequirement(RolesNames.Admin, RolesNames.Professional)));

            authBuilder.AddPolicy(PolicyNames.PatientOrProfessional, policy =>
                policy.Requirements.Add(new RoleRequirement(RolesNames.Patient, RolesNames.Professional)));

            authBuilder.AddPolicy(PolicyNames.PatientOrProfessionalOrAdmin, policy =>
                policy.Requirements.Add(new RoleRequirement(RolesNames.Admin, RolesNames.Patient, RolesNames.Professional)));

            services.AddSingleton<IAuthorizationHandler, RoleAuthorizationHandler>();
        }
    }
}
