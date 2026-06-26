using Logistics.Domain.Enums;

namespace Logistics.Application.DTOs;

public sealed record PaqueteDto(decimal PesoKg, decimal LargoCm, decimal AnchoCm, decimal AltoCm, TipoPaquete TipoPaquete);
