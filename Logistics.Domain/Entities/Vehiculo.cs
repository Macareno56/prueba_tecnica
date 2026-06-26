using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Entities;

public sealed class Vehiculo
{
    public Guid Id { get; private set; }
    public string Placa { get; private set; } = string.Empty;
    public decimal CapacidadPesoKg { get; private set; }
    public decimal CapacidadVolumenM3 { get; private set; }
    public decimal CargaActualPesoKg { get; private set; }
    public decimal CargaActualVolumenM3 { get; private set; }
    public bool Activo { get; private set; }

    private Vehiculo() { }

    public Vehiculo(Guid id, string placa, decimal capacidadPesoKg, decimal capacidadVolumenM3, bool activo = true)
    {
        Id = id;
        Placa = placa;
        CapacidadPesoKg = capacidadPesoKg;
        CapacidadVolumenM3 = capacidadVolumenM3;
        Activo = activo;
    }

    public bool TieneCapacidad(decimal peso, decimal volumen) =>
        Activo && (CargaActualPesoKg + peso <= CapacidadPesoKg) && (CargaActualVolumenM3 + volumen <= CapacidadVolumenM3);

    public void AsignarCarga(decimal peso, decimal volumen)
    {
        if (!TieneCapacidad(peso, volumen))
        {
            throw new BusinessRuleException("El vehiculo no tiene capacidad disponible.");
        }

        CargaActualPesoKg += peso;
        CargaActualVolumenM3 += volumen;
    }

    public void LiberarCarga(decimal peso, decimal volumen)
    {
        CargaActualPesoKg = Math.Max(0, CargaActualPesoKg - peso);
        CargaActualVolumenM3 = Math.Max(0, CargaActualVolumenM3 - volumen);
    }
}
