using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Interfaces.Services;

namespace Logistics.Domain.Services;

public sealed class AsignacionService : IAsignacionService
{
    public Vehiculo SeleccionarVehiculoConMenorCarga(IReadOnlyList<Vehiculo> vehiculos, Paquete paquete)
    {
        var candidatos = vehiculos
            .Where(v => v.TieneCapacidad(paquete.PesoKg, paquete.VolumenM3))
            .OrderBy(v => v.CargaActualPesoKg)
            .ThenBy(v => v.CargaActualVolumenM3)
            .ToList();

        if (candidatos.Count == 0)
        {
            throw new BusinessRuleException("No hay vehiculos con capacidad disponible para el envio.");
        }

        return candidatos[0];
    }
}
