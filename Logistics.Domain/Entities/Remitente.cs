using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Remitente
{
    public string Nombre { get; private set; } = string.Empty;
    public Telefono Telefono { get; private set; } = new("3000000000");
    public Direccion Direccion { get; private set; } = new("N/A");

    private Remitente() { }

    public Remitente(string nombre, Telefono telefono, Direccion direccion)
    {
        Nombre = string.IsNullOrWhiteSpace(nombre) ? throw new ArgumentException("Nombre remitente obligatorio") : nombre.Trim();
        Telefono = telefono;
        Direccion = direccion;
    }
}
