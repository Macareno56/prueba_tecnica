using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Destinatario
{
    public string Nombre { get; private set; } = string.Empty;
    public Telefono Telefono { get; private set; } = new("3000000000");
    public Direccion Direccion { get; private set; } = new("N/A");

    private Destinatario() { }

    public Destinatario(string nombre, Telefono telefono, Direccion direccion)
    {
        Nombre = string.IsNullOrWhiteSpace(nombre) ? throw new ArgumentException("Nombre destinatario obligatorio") : nombre.Trim();
        Telefono = telefono;
        Direccion = direccion;
    }
}
