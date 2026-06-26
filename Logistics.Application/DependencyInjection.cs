using FluentValidation;
using Logistics.Application.Common.Mapping;
using Logistics.Application.Envios.Handlers;
using Logistics.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        services.AddScoped<CrearEnvioHandler>();
        services.AddScoped<ActualizarEstadoEnvioHandler>();
        services.AddScoped<AsignarEnvioHandler>();
        services.AddScoped<GetEnvioByCodigoHandler>();
        services.AddScoped<GetEnviosHandler>();
        services.AddScoped<GetEnviosAtrasadosHandler>();
        services.AddScoped<Conductores.Handlers.GetConductoresHandler>();
        services.AddScoped<Conductores.Handlers.GetConductorMetricasHandler>();
        services.AddScoped<Vehiculos.Handlers.GetVehiculosHandler>();
        services.AddScoped<Vehiculos.Handlers.GetVehiculosDisponiblesHandler>();

        services.AddScoped<IValidator<Envios.Commands.CrearEnvioCommand>, CrearEnvioCommandValidator>();
        services.AddScoped<IValidator<Envios.Commands.ActualizarEstadoEnvioCommand>, ActualizarEstadoEnvioCommandValidator>();
        services.AddScoped<IValidator<Envios.Commands.AsignarEnvioCommand>, AsignarEnvioCommandValidator>();

        return services;
    }
}
