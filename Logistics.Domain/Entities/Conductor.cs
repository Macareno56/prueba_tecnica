namespace Logistics.Domain.Entities;

public sealed class Conductor
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public Guid? VehiculoAsignadoId { get; private set; }

    private Conductor() { }

    public Conductor(Guid id, string nombre, bool activo = true)
    {
        Id = id;
        Nombre = nombre;
        Activo = activo;
    }

    public void AsignarVehiculo(Guid vehiculoId) => VehiculoAsignadoId = vehiculoId;
}
