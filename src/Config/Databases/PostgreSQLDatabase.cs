using Application.Ports.Inbound.Patient;
using Infrastructure.Database;
using Infrastructure.Repositories.PostgreSQL;
using Microsoft.EntityFrameworkCore;

namespace Config.Database
{
    public static class PostgreSQLDatabase
    {
        public static void AddPostgreSQLConnection(this IServiceCollection services)
        {
            services.AddDbContext<PostgreSQLDbContext>((serviceProvider, options) =>
            {
                LoadEnv enviroments = serviceProvider.GetRequiredService<LoadEnv>();

                options.UseNpgsql(enviroments.DefaultConnection,
                    npgsqlOptions =>
                    {
                        npgsqlOptions.MigrationsAssembly("PatientAPI");
                        npgsqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 3,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorCodesToAdd: null);
                    });

                options.EnableSensitiveDataLogging(false);
                options.EnableServiceProviderCaching();
            });

            services.AddScoped<IPatientRepositoryInboundPort, PatientRepositoryInboundAdapter>();
        }
    }
}
