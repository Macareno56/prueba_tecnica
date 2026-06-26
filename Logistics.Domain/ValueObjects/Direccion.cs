using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

public sealed record Direccion
{
    public string Value { get; }

    public Direccion(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessRuleException("La direccion es obligatoria.");
        }

        Value = value.Trim();
    }

    public override string ToString() => Value;
}
