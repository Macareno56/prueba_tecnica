using Logistics.Application.Conductores.Queries;
using Logistics.Application.DTOs;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Conductores.Handlers;

public sealed class GetConductorMetricasHandler(IConductorRepository conductorRepository, IEnvioRepository envioRepository)
{
    public async Task<ConductorMetricasDto> Handle(GetConductorMetricasQuery query, CancellationToken cancellationToken = default)
    {
        var conductor = await conductorRepository.GetByIdAsync(query.ConductorId, cancellationToken)
            ?? throw new NotFoundException("Conductor no encontrado.");

        var envios = await envioRepository.GetAllAsync(cancellationToken);
        var asignados = envios.Where(e => e.ConductorAsignadoId == conductor.Id).ToList();

        var entregados = asignados.Where(e => e.Estado == EstadoEnvio.ENTREGADO).ToList();
        var cancelados = asignados.Count(e => e.Estado == EstadoEnvio.CANCELADO);
        var enTransito = asignados.Count(e => e.Estado == EstadoEnvio.EN_TRANSITO);
        var entregadosOnTime = entregados.Count(e => e.FechaCompromiso.Date >= DateTime.UtcNow.Date || e.Estado == EstadoEnvio.ENTREGADO);

        var horas = entregados.Select(e => (e.FechaCompromiso - e.FechaCreacion).TotalHours).DefaultIfEmpty(0).Average();
        var sla = entregados.Count == 0 ? 0 : (decimal)entregadosOnTime / entregados.Count * 100m;
        var pesoTotal = asignados.Sum(e => e.Paquete.PesoKg);

        return new ConductorMetricasDto(conductor.Id, conductor.Nombre, asignados.Count, entregados.Count, cancelados, enTransito, horas, decimal.Round(sla, 2), pesoTotal);
    }
}
