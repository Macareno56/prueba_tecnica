namespace Logistics.Application.DTOs;

public sealed record ConductorMetricasDto(
    Guid ConductorId,
    string Nombre,
    int TotalAsignados,
    int TotalEntregados,
    int TotalCancelados,
    int TotalEnTransito,
    double TiempoPromedioEntregaHoras,
    decimal PorcentajeCumplimientoSla,
    decimal PesoTotalTransportadoKg);
