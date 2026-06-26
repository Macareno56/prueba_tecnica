using Logistics.Domain.Entities;
using Logistics.Domain.Enums;

namespace Logistics.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(LogisticsDbContext context)
    {
        if (!context.Vehiculos.Any())
        {
            var v1 = new Vehiculo(Guid.NewGuid(), "ABC-123", 500, 10);
            var v2 = new Vehiculo(Guid.NewGuid(), "DEF-456", 300, 6);
            var v3 = new Vehiculo(Guid.NewGuid(), "GHI-789", 800, 15);

            var c1 = new Conductor(Guid.NewGuid(), "Juan Perez");
            var c2 = new Conductor(Guid.NewGuid(), "Maria Lopez");
            var c3 = new Conductor(Guid.NewGuid(), "Carlos Ruiz");

            c1.AsignarVehiculo(v1.Id);
            c2.AsignarVehiculo(v2.Id);
            c3.AsignarVehiculo(v3.Id);

            context.Vehiculos.AddRange(v1, v2, v3);
            context.Conductores.AddRange(c1, c2, c3);

            await context.SaveChangesAsync();
        }

        if (!context.Envios.Any())
        {
            var envio = new Envio(
                Guid.NewGuid(),
                new Domain.ValueObjects.CodigoRastreo("CM-ABCDEFG1"),
                new Remitente("Cliente Demo", new Domain.ValueObjects.Telefono("3001234567"), new Domain.ValueObjects.Direccion("Calle 1")),
                new Destinatario("Destino Demo", new Domain.ValueObjects.Telefono("3007654321"), new Domain.ValueObjects.Direccion("Carrera 2")),
                new Paquete(2, 20, 20, 20, TipoPaquete.PAQUETE),
                TipoServicio.ESTANDAR,
                new Domain.ValueObjects.Ciudad("Bogota"),
                new Domain.ValueObjects.Ciudad("Medellin"),
                20000,
                DateTime.UtcNow.AddDays(5));

            context.Envios.Add(envio);
            await context.SaveChangesAsync();
        }
    }
}
