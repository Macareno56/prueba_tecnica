using System.Text.RegularExpressions;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

public sealed record Telefono
{
    private static readonly Regex Pattern = new("^[36][0-9]{9}$", RegexOptions.Compiled);

    public string Value { get; }

    public Telefono(string value)
    {
        if (!Pattern.IsMatch(value ?? string.Empty))
        {
            throw new BusinessRuleException("El telefono debe tener 10 digitos e iniciar en 3 o 6.");
        }

        Value = value;
    }

    public override string ToString() => Value;
}
