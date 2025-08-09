using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Application.Ports.Driven.Auth;
using Infrastructure.Providers.Auth;
using Infrastructure.Providers.Auth.Jwt;
using Config.Auth.Policies;

namespace Config.Auth
{
    public static class JWTBearer
    {
        public static WebApplicationBuilder AddJWTSecurityGuard(WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<LoadEnv>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        LoadEnv appSettings = context.HttpContext.RequestServices.GetRequiredService<LoadEnv>();

                        TokenValidationParameters tokenValidationParameters = new()
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = appSettings.JwtIssuer,
                            ValidAudience = appSettings.JwtAudience,
                            IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(appSettings.JwtSecret))
                        };

                        options.TokenValidationParameters = tokenValidationParameters;

                        return Task.CompletedTask;
                    }
                };
            });

            RoleBasedAccessControll.AddPolicies(builder.Services);

            builder.Services.AddScoped<IAuthServiceDrivenPort, AuthServiceClientDrivenAdapter>();
            builder.Services.AddScoped<ITokenDecoderDrivenPort, JwtTokenDecoderDrivenAdapter>();

            return builder;
        }
    }
}
