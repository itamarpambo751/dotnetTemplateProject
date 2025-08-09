using Infrastructure.Ports.Driven.Caching;
using Infrastructure.Providers.Caching;
using StackExchange.Redis;

namespace Config.Database
{
    public static class RedisCaching
    {
        public static void AddRedisConnection(this IServiceCollection services)
        {
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                LoadEnv enviroments = sp.GetRequiredService<LoadEnv>();

                return ConnectionMultiplexer.Connect(new ConfigurationOptions
                {
                    EndPoints = { { enviroments.RedisHost ?? "localhost", int.Parse(enviroments.RedisPort ?? "6379") } },
                    User = enviroments.RedisInstanceName,
                    Password = enviroments.RedisPassword
                });
            });

            services.AddScoped<ICacheRepositoryDrivenPort, RedisRepositoryDrivenAdapter>();
        }
    }
}
