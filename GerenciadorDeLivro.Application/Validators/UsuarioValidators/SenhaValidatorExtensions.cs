using FluentValidation;

namespace GerenciadorDeLivro.Application.Validators.UsuarioValidators;

public static class SenhaValidatorExtensions
{
    public static IRuleBuilderOptions<T, string> AplicarRegrasDeSenha<T>(this IRuleBuilder<T, string> rule)
        => rule.NotEmpty().WithMessage("A senha deve ser informada.")
            .MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.")
            .MaximumLength(128).WithMessage("A senha deve ter no máximo 128 caracteres.");
}
