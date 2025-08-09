using Application.Ports.Inbound.Settings;
using Infrastructure.Repositories.Mongodb;
using Infrastructure.Database;

namespace Config.Database
{
    public static class MongoDatabase
    {
        public static void AddMongodbConnection(this IServiceCollection services)
        {
            services.AddSingleton(sp =>
            {
                LoadEnv enviroments = sp.GetRequiredService<LoadEnv>();

                return new MongoDbContext
                {
                    ConnectionString = enviroments.MongoConnectionString,
                    DatabaseName = enviroments.MongoDatabaseName,
                    Tables = new TablesCollection
                    {
                        Settings = enviroments.MongoSettingsTable
                    }
                };
            });

            services.AddScoped<ISettingsRepositoryInboundPort, SettingsRepositoryInboundAdapter>();
        }
    }
}
