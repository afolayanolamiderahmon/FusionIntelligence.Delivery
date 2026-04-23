using Microsoft.OpenApi.Models;

namespace FusionIntelligence.Delivery.Api.Extensions;

public static class SwaggerServiceCollectionExtensions
{

    public static IServiceCollection AddConfiguredSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(opts =>
        {
            opts.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Fusion Intelligence Delivery API",
                Version = "v1",
                Description = "Order & delivery management service (assessment project)."
            });

            var scheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter the JWT issued by POST /api/auth/login. " +
                              "Format: just the token — Swagger adds the \"Bearer \" prefix."
            };

            opts.AddSecurityDefinition("Bearer", scheme);
            opts.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                }] = Array.Empty<string>()
            });
        });

        return services;
    }
}
