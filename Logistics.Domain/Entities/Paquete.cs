using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.Entities;

public sealed class Paquete
{
    public decimal PesoKg { get; private set; }
    public decimal LargoCm { get; private set; }
    public decimal AnchoCm { get; private set; }
    public decimal AltoCm { get; private set; }
    public TipoPaquete TipoPaquete { get; private set; }

    public decimal VolumenM3 => (LargoCm / 100m) * (AnchoCm / 100m) * (AltoCm / 100m);

    private Paquete() { }

    public Paquete(decimal pesoKg, decimal largoCm, decimal anchoCm, decimal altoCm, TipoPaquete tipoPaquete)
    {
        if (pesoKg < 0.1m || pesoKg > 100m) throw new BusinessRuleException("Peso invalido: minimo 0.1 y maximo 100 kg.");
        if (largoCm < 1 || largoCm > 200 || anchoCm < 1 || anchoCm > 200 || altoCm < 1 || altoCm > 200)
            throw new BusinessRuleException("Dimensiones invalidas: minimo 1 cm y maximo 200 cm.");

        PesoKg = pesoKg;
        LargoCm = largoCm;
        AnchoCm = anchoCm;
        AltoCm = altoCm;
        TipoPaquete = tipoPaquete;
    }
}
