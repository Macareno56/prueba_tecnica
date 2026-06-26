using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class EnvioConfiguration : IEntityTypeConfiguration<Envio>
{
    public void Configure(EntityTypeBuilder<Envio> builder)
    {
        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.CodigoRastreo, vo =>
        {
            vo.Property(p => p.Value).HasColumnName("CodigoRastreo").HasMaxLength(11).IsRequired();
            vo.HasIndex(p => p.Value).IsUnique();
        });

        builder.Property(x => x.FechaCreacion).IsRequired();
        builder.Property(x => x.Estado).IsRequired();
        builder.Property(x => x.TipoServicio).IsRequired();
        builder.Property(x => x.Tarifa).HasColumnType("decimal(18,2)");
        builder.Property(x => x.FechaCompromiso).IsRequired();

        builder.OwnsOne(x => x.CiudadOrigen, vo => vo.Property(p => p.Value).HasColumnName("CiudadOrigen").HasMaxLength(50).IsRequired());
        builder.OwnsOne(x => x.CiudadDestino, vo => vo.Property(p => p.Value).HasColumnName("CiudadDestino").HasMaxLength(50).IsRequired());

        builder.OwnsOne(x => x.Remitente, r =>
        {
            r.Property(p => p.Nombre).HasColumnName("RemitenteNombre").HasMaxLength(120).IsRequired();
            r.OwnsOne(p => p.Telefono, t => t.Property(v => v.Value).HasColumnName("RemitenteTelefono").HasMaxLength(10).IsRequired());
            r.OwnsOne(p => p.Direccion, d => d.Property(v => v.Value).HasColumnName("RemitenteDireccion").HasMaxLength(250).IsRequired());
        });

        builder.OwnsOne(x => x.Destinatario, d =>
        {
            d.Property(p => p.Nombre).HasColumnName("DestinatarioNombre").HasMaxLength(120).IsRequired();
            d.OwnsOne(p => p.Telefono, t => t.Property(v => v.Value).HasColumnName("DestinatarioTelefono").HasMaxLength(10).IsRequired());
            d.OwnsOne(p => p.Direccion, a => a.Property(v => v.Value).HasColumnName("DestinatarioDireccion").HasMaxLength(250).IsRequired());
        });

        builder.OwnsOne(x => x.Paquete, p =>
        {
            p.Property(x => x.PesoKg).HasColumnName("PesoKg").HasColumnType("decimal(18,2)");
            p.Property(x => x.LargoCm).HasColumnName("LargoCm").HasColumnType("decimal(18,2)");
            p.Property(x => x.AnchoCm).HasColumnName("AnchoCm").HasColumnType("decimal(18,2)");
            p.Property(x => x.AltoCm).HasColumnName("AltoCm").HasColumnType("decimal(18,2)");
            p.Property(x => x.TipoPaquete).HasColumnName("TipoPaquete");
        });

        builder.HasMany(x => x.HistorialEstados)
            .WithOne()
            .HasForeignKey(x => x.EnvioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
