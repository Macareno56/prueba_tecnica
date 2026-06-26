using AutoMapper;
using Logistics.Application.DTOs;
using Logistics.Domain.Entities;

namespace Logistics.Application.Common.Mapping;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Vehiculo, VehiculoDto>();

        CreateMap<Envio, EnvioDto>()
            .ForCtorParam("CodigoRastreo", opt => opt.MapFrom(src => src.CodigoRastreo.Value))
            .ForCtorParam("Remitente", opt => opt.MapFrom(src => new PersonaDto(src.Remitente.Nombre, src.Remitente.Telefono.Value, src.Remitente.Direccion.Value)))
            .ForCtorParam("Destinatario", opt => opt.MapFrom(src => new PersonaDto(src.Destinatario.Nombre, src.Destinatario.Telefono.Value, src.Destinatario.Direccion.Value)))
            .ForCtorParam("Paquete", opt => opt.MapFrom(src => new PaqueteDto(src.Paquete.PesoKg, src.Paquete.LargoCm, src.Paquete.AnchoCm, src.Paquete.AltoCm, src.Paquete.TipoPaquete)))
            .ForCtorParam("CiudadOrigen", opt => opt.MapFrom(src => src.CiudadOrigen.Value))
            .ForCtorParam("CiudadDestino", opt => opt.MapFrom(src => src.CiudadDestino.Value))
            .ForCtorParam("ConductorAsignado", opt => opt.MapFrom(src => src.ConductorAsignadoId))
            .ForCtorParam("VehiculoAsignado", opt => opt.MapFrom(src => src.VehiculoAsignadoId));
    }
}
