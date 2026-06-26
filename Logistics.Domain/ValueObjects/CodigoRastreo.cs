using System.Text.RegularExpressions;
using Logistics.Domain.Exceptions;

namespace Logistics.Domain.ValueObjects;

public sealed record CodigoRastreo
{
    private static readonly Regex FormatRegex = new("^CM-[A-Z0-9]{8}$", RegexOptions.Compiled);

    public string Value { get; }

    public CodigoRastreo(string value)
    {
        if (!FormatRegex.IsMatch(value ?? string.Empty))
        {
            throw new BusinessRuleException("El codigo de rastreo debe cumplir formato CM-XXXXXXXX.");
        }

        Value = value;
    }

    public static CodigoRastreo NewCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        var suffix = new string(Enumerable.Range(0, 8).Select(_ => chars[random.Next(chars.Length)]).ToArray());
        return new CodigoRastreo($"CM-{suffix}");
    }

    public override string ToString() => Value;
}
