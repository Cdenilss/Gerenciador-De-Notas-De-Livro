using FluentAssertions;
using GerenciadorDeLivro.Application.Commands.UsuarioCommands;
using GerenciadorDeLivro.Application.Validators.UsuarioValidators;

namespace GerenciadorDeLivro.Test.Application.UsuarioHandlerTests;

public class ValidacaoSenhaTest
{
    [Theory]
    [InlineData("")]
    [InlineData("1234567")]
    public void CadastroERecuperacaoRejeitamSenhaCurta(string senha)
    {
        var cadastro = new InsertUsuarioCommand { Nome = "Ana", Email = "ana@teste.com", Senha = senha };
        var recuperacao = new ChangePasswordCommand("ana@teste.com", "12345", senha);
        new InsertUsuarioValidator().Validate(cadastro).IsValid.Should().BeFalse();
        new ChangePasswordValidator().Validate(recuperacao).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(8, true)]
    [InlineData(128, true)]
    [InlineData(129, false)]
    public void CadastroERecuperacaoAplicamOsMesmosLimites(int tamanho, bool valido)
    {
        var senha = new string('a', tamanho);
        var cadastro = new InsertUsuarioCommand { Nome = "Ana", Email = "ana@teste.com", Senha = senha };
        var recuperacao = new ChangePasswordCommand("ana@teste.com", "12345", senha);
        new InsertUsuarioValidator().Validate(cadastro).IsValid.Should().Be(valido);
        new ChangePasswordValidator().Validate(recuperacao).IsValid.Should().Be(valido);
    }
}
