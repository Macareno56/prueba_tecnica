using FluentValidation;
using Logistics.Application.Envios.Commands;

namespace Logistics.Application.Validators;

public sealed class CrearEnvioCommandValidator : AbstractValidator<CrearEnvioCommand>
{
    public CrearEnvioCommandValidator()
    {
        RuleFor(x => x.NombreRemitente).NotEmpty();
        RuleFor(x => x.TelefonoRemitente).NotEmpty();
        RuleFor(x => x.DireccionRemitente).NotEmpty();
        RuleFor(x => x.NombreDestinatario).NotEmpty();
        RuleFor(x => x.TelefonoDestinatario).NotEmpty();
        RuleFor(x => x.DireccionDestinatario).NotEmpty();
        RuleFor(x => x.PesoKg).InclusiveBetween(0.1m, 100m);
        RuleFor(x => x.LargoCm).InclusiveBetween(1m, 200m);
        RuleFor(x => x.AnchoCm).InclusiveBetween(1m, 200m);
        RuleFor(x => x.AltoCm).InclusiveBetween(1m, 200m);
    }
}
