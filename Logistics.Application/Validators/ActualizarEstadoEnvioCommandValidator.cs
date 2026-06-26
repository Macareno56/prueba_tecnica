using FluentValidation;
using Logistics.Application.Envios.Commands;
using Logistics.Domain.Enums;

namespace Logistics.Application.Validators;

public sealed class ActualizarEstadoEnvioCommandValidator : AbstractValidator<ActualizarEstadoEnvioCommand>
{
    public ActualizarEstadoEnvioCommandValidator()
    {
        RuleFor(x => x.EnvioId).NotEmpty();
        RuleFor(x => x.EstadoNuevo).InclusiveBetween((int)EstadoEnvio.CREADO, (int)EstadoEnvio.CANCELADO);
        RuleFor(x => x.UsuarioResponsable).NotEmpty();
        When(x => x.EstadoNuevo == (int)EstadoEnvio.CANCELADO, () =>
        {
            RuleFor(x => x.Motivo).NotEmpty().MinimumLength(5);
        });
    }
}
