using Logistics.Application.Common.Interfaces;
using Logistics.Domain.Interfaces.Repositories;
using Logistics.Domain.Interfaces.Services;
using Logistics.Domain.Services;
using Logistics.Infrastructure.Persistence;
using Logistics.Infrastructure.Repositories;
using Logistics.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, string environmentName)
    {
        var conn = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=LogisticsDb;Trusted_Connection=True;TrustServerCertificate=True";

        if (string.Equals(environmentName, "Test", StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<LogisticsDbContext>(opt => opt.UseInMemoryDatabase("LogisticsIntegrationDb"));
        }
        else
        {
            services.AddDbContext<LogisticsDbContext>(opt => opt.UseSqlServer(conn));
        }

        services.AddScoped<IEnvioRepository, EnvioRepository>();
        services.AddScoped<IConductorRepository, ConductorRepository>();
        services.AddScoped<IVehiculoRepository, VehiculoRepository>();

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        services.AddScoped<ITarifaService, TarifaService>();
        services.AddScoped<IBusinessDaysCalculator, BusinessDaysCalculator>();
        services.AddScoped<IAsignacionService, AsignacionService>();

        return services;
    }
}
