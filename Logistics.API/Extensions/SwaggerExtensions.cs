using Microsoft.OpenApi.Models;

namespace Logistics.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerConfig(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Logistics API",
                Version = "v1",
                Description = "API REST para gestion de envios y logistica"
            });
        });

        return services;
    }
}
