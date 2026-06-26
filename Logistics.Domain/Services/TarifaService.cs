using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Interfaces.Services;

namespace Logistics.Domain.Services;

public sealed class TarifaService : ITarifaService
{
    private static readonly Dictionary<TipoServicio, decimal> Base = new()
    {
        [TipoServicio.ESTANDAR] = 8000m,
        [TipoServicio.EXPRESS] = 15000m,
        [TipoServicio.MISMO_DIA] = 25000m
    };

    private static readonly Dictionary<string, decimal> Distance = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Bogota-Medellin"] = 12000m,
        ["Bogota-Cali"] = 9000m,
        ["Bogota-Barranquilla"] = 20000m,
        ["Medellin-Cali"] = 8000m,
        ["Medellin-Barranquilla"] = 15000m,
        ["Cali-Barranquilla"] = 18000m
    };

    public decimal Calcular(TipoServicio tipoServicio, decimal pesoKg, TipoPaquete tipoPaquete, string ciudadOrigen, string ciudadDestino)
    {
        var baseTarifa = Base[tipoServicio];
        var pesoExtra = Math.Max(0m, pesoKg - 2m);
        var recargoPeso = Math.Ceiling(pesoExtra) * 1500m;

        if (ciudadOrigen.Equals(ciudadDestino, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException("Origen y destino deben ser diferentes para calcular distancia.");
        }

        var key = CanonicalKey(ciudadOrigen, ciudadDestino);
        if (!Distance.TryGetValue(key, out var distancia))
        {
            throw new BusinessRuleException("No existe tarifa de distancia para la ruta indicada.");
        }

        var subtotal = baseTarifa + recargoPeso + distancia;

        var factor = tipoPaquete switch
        {
            TipoPaquete.FRAGIL => 1.30m,
            TipoPaquete.PERECEDERO => 1.25m,
            _ => 1.00m
        };

        return decimal.Round(subtotal * factor, 2, MidpointRounding.AwayFromZero);
    }

    private static string CanonicalKey(string a, string b)
    {
        var ordered = new[] { a.Trim(), b.Trim() }.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToArray();
        return $"{ordered[0]}-{ordered[1]}";
    }
}
