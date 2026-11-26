using FluentValidation;
using GerenciadorDeLivro.Application.Commands.UsuarioCommands;

namespace GerenciadorDeLivro.Application.Validators.UsuarioValidators;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(command => command.NewPassword).AplicarRegrasDeSenha();
    }
}
