namespace Logistics.Application.DTOs;

public sealed record VehiculoDto(
    Guid Id,
    string Placa,
    decimal CapacidadPesoKg,
    decimal CapacidadVolumenM3,
    decimal CargaActualPesoKg,
    decimal CargaActualVolumenM3,
    bool Activo);
