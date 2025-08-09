using Application.Exceptions;

namespace Config
{

    public class LoadEnv
    {
        public string DefaultConnection { get; }

        public string MongoConnectionString { get; }
        public string MongoDatabaseName { get; }
        public string MongoSettingsTable { get; }

        public string RedisHost { get; }
        public string RedisPort { get; }
        public string RedisPassword { get; }
        public string RedisSsl { get; }
        public string RedisAbortConnect { get; }
        public string RedisConnectTimeout { get; }
        public string RedisConnectRetry { get; }
        public string RedisInstanceName { get; }
        public string RedisConnectionString { get; }

        public string LogLevelDefault { get; }
        public string LogLevelAspNetCore { get; }
        public string LogLevelEfCore { get; }

        public string AllowedHosts { get; }

        public string ApiKey { get; }

        public string JwtSecret { get; }
        public string JwtIssuer { get; }
        public string JwtAudience { get; }

        public LoadEnv()
        {
            DefaultConnection = Require("ConnectionStrings__DefaultConnection");

            MongoConnectionString = Require("MongoDatabase__ConnectionString");
            MongoDatabaseName = Require("MongoDatabase__DatabaseName");
            MongoSettingsTable = Require("MongoDatabase__Tables__Settings");

            RedisHost = Require("Redis__Host");
            RedisPort = Require("Redis__Port");
            RedisPassword = RequireOptional("Redis__Password");
            RedisSsl = Require("Redis__Ssl");
            RedisAbortConnect = Require("Redis__AbortConnect");
            RedisConnectTimeout = Require("Redis__ConnectTimeout");
            RedisConnectRetry = Require("Redis__ConnectRetry");
            RedisInstanceName = Require("Redis__InstanceName");
            RedisConnectionString = Require("Redis__ConnectionString");

            LogLevelDefault = Require("Logging__LogLevel__Default");
            LogLevelAspNetCore = Require("Logging__LogLevel__Microsoft__AspNetCore");
            LogLevelEfCore = Require("Logging__LogLevel__Microsoft__EntityFrameworkCore__Database__Command");

            AllowedHosts = Require("AllowedHosts");

            ApiKey = Require("ApiKeySettings__Key");

            JwtSecret = Require("Jwt__Secret");
            JwtIssuer = Require("Jwt__Issuer");
            JwtAudience = Require("Jwt__Audience");
        }

        private static string RequireOptional(string variable)
        {
            return Environment.GetEnvironmentVariable(variable) ?? string.Empty;
        }

        private static string Require(string variable, bool allowEmpty = false)
        {
            var value = Environment.GetEnvironmentVariable(variable);

            if (value is null || (!allowEmpty && string.IsNullOrWhiteSpace(value)))
                throw new MissingEnvironmentVariableException(variable);

            return value;
        }
    }
}
