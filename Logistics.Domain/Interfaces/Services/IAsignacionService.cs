using Logistics.Domain.Entities;

namespace Logistics.Domain.Interfaces.Services;

public interface IAsignacionService
{
    Vehiculo SeleccionarVehiculoConMenorCarga(IReadOnlyList<Vehiculo> vehiculos, Paquete paquete);
}
