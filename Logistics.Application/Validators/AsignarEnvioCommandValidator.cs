using FluentValidation;
using Logistics.Application.Envios.Commands;

namespace Logistics.Application.Validators;

public sealed class AsignarEnvioCommandValidator : AbstractValidator<AsignarEnvioCommand>
{
    public AsignarEnvioCommandValidator()
    {
        RuleFor(x => x.EnvioId).NotEmpty();
        RuleFor(x => x.ConductorId).NotEmpty();
        RuleFor(x => x.UsuarioResponsable).NotEmpty();
    }
}
