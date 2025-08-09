using Microsoft.OpenApi.Models;

namespace Config.Docs
{
    public static class SwaggerDoc
    {
        public static void AddSwagger(IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "API de Gestão de Pacientes - Plataforma Baika + Saúde",
                    Version = "v1.0.0", 
                    Description = @"Esta API permite a gestão completa de pacientes na plataforma Baika + Saúde. 
                    
Inclui funcionalidades como:
- Criação, consulta, atualização e remoção de pacientes;
- Configurações pessoais e de localização;
- Filtros por tipo de paciente (nacional, estrangeiro) e estado de perfil (preenchido ou não);
- Acesso por perfis distintos: Administrador, Profissional de Saúde e o próprio paciente (contexto 'self').

Esta documentação está estruturada para permitir uma navegação clara por contexto e segurança baseada em JWT.",
                    Contact = new OpenApiContact
                    {
                        Name = "Teramed Sistemas de Saúde, S.A.",
                        Url = new Uri("https://www.baikasaude.com"),
                        Email = "suporte@baikasaude.com"
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Licença de Uso Restrito",
                        Url = new Uri("https://www.baikasaude.com/terms-conditions")
                    }
                });

                c.EnableAnnotations();

                var xmlFile = "PatientAPI.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
                }

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Autenticação JWT usando o esquema Bearer. \n\nExemplo: 'Bearer {token}'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "Chave de acesso para autenticação via API Key. Enviar no cabeçalho: 'X-API-KEY: {chave}'",
                    Name = "X-API-KEY",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "ApiKey"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                c.OperationFilter<AuthOperationFilter>();
            });
        }
    }
}
