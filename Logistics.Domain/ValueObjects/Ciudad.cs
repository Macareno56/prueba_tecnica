using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

public sealed record Ciudad
{
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        "Bogota", "Medellin", "Cali", "Barranquilla"
    };

    public string Value { get; }

    public Ciudad(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Allowed.Contains(value.Trim()))
        {
            throw new BusinessRuleException("Ciudad invalida. Solo se permite: Bogota, Medellin, Cali, Barranquilla.");
        }

        Value = Normalize(value);
    }

    private static string Normalize(string value)
    {
        var v = value.Trim();
        return v.Equals("Bogota", StringComparison.OrdinalIgnoreCase) ? "Bogota"
            : v.Equals("Medellin", StringComparison.OrdinalIgnoreCase) ? "Medellin"
            : v.Equals("Cali", StringComparison.OrdinalIgnoreCase) ? "Cali"
            : "Barranquilla";
    }

    public override string ToString() => Value;
}
