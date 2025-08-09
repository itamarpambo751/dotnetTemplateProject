using System.Text.Json.Serialization;
using Config.Database;
using System.Text.Json;
using Config.Auth;
using Config.Docs;
using Application.Modules;
using Config.HttpClient;
using Api.JsonConverters;
using Api.Middleware;
using Mapster;

namespace Config;

public static class AppConfigSetup
{
    public static WebApplication CreateApplication(WebApplicationBuilder builder)
    {
        ConfigureEnvirommentVars(builder.Services);

        ConfigureCaching(builder.Services);

        ConfigureDatabases(builder.Services);

        ConfigureControllers(builder.Services);

        ConfigureDocs(builder.Services);

        ConfigureModules(builder.Services);

        ConfigureHttp(builder.Services);

        WebApplication webApplication = JWTBearer.AddJWTSecurityGuard(builder).Build();

        MapControllers(webApplication);

        ConfigureMiddlewares(webApplication);

        return webApplication;
    }

    private static void ConfigureEnvirommentVars(IServiceCollection services)
    {
        services.AddSingleton(new LoadEnv());
        services.AddMapster();
    }

    private static void ConfigureControllers(IServiceCollection services)
    {
        services.AddHealthChecks();
        services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.JsonSerializerOptions.Converters.Add(new DateUtcJsonConverter());
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });
    }

    private static void MapControllers(WebApplication webApplication)
    {
        webApplication.MapControllers();
        webApplication.UseSwagger();
        webApplication.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Patient API v1");
            c.RoutePrefix = "swagger";
        });
    }

    private static void ConfigureHttp(IServiceCollection services)
    {
        HttpClientConfig.AddHttpClient(services);
    }
    private static void ConfigureModules(IServiceCollection services)
    {
        Modules.UseModules(services);
    }

    private static void ConfigureDocs(IServiceCollection services)
    {
        SwaggerDoc.AddSwagger(services);
    }

    private static void ConfigureMiddlewares(WebApplication webApplication)
    {
        CustomHandlingMiddleware.UseCustomMiddlewares(webApplication);
    }

    private static void ConfigureCaching(IServiceCollection services)
    {
        RedisCaching.AddRedisConnection(services);
    }

    private static void ConfigureDatabases(IServiceCollection services)
    {
        PostgreSQLDatabase.AddPostgreSQLConnection(services);
        MongoDatabase.AddMongodbConnection(services);
    }
}