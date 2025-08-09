using Application.Ports.Driven.Auth;
using Infrastructure.Providers.Auth;

namespace Config.HttpClient
{
    public static class HttpClientConfig
    {
        public static void AddHttpClient(IServiceCollection services)
        {
            services.AddHttpClient();

            services.AddHttpClient<IAuthServiceDrivenPort, AuthServiceClientDrivenAdapter>(client =>
            {
              client.BaseAddress = new Uri("https://auth.baikasaude.click/api/v1/");
              client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
        }
    }
}