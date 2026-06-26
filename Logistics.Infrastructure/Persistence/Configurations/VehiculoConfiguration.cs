using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class VehiculoConfiguration : IEntityTypeConfiguration<Vehiculo>
{
    public void Configure(EntityTypeBuilder<Vehiculo> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Placa).HasMaxLength(10).IsRequired();
        builder.HasIndex(x => x.Placa).IsUnique();
        builder.Property(x => x.CapacidadPesoKg).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(x => x.CapacidadVolumenM3).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(x => x.CargaActualPesoKg).HasColumnType("decimal(18,2)");
        builder.Property(x => x.CargaActualVolumenM3).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Activo).IsRequired();
    }
}
