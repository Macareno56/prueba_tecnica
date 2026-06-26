using Logistics.Domain.Entities;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Interfaces.Services;

public interface ITarifaService
{
    decimal Calcular(TipoServicio tipoServicio, decimal pesoKg, TipoPaquete tipoPaquete, string ciudadOrigen, string ciudadDestino);
}
