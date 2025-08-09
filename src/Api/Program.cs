
using DotNetEnv;
using Payment.Config;

Env.Load();

AppConfig.CreateWebApplicationBuilder(args).Run();