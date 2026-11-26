using FluentAssertions;
using GerenciadorDeLivro.Application.Commands.UsuarioCommands;
using GerenciadorDeLivro.Core.Entities;
using GerenciadorDeLivro.Core.Repository;
using NSubstitute;

namespace GerenciadorDeLivro.Test.Application.UsuarioHandlerTests;

public class PutUsuarioHandlerTest
{
    [Fact]
    public async Task AtualizaQuandoEmailNaoPertenceAOutroUsuario()
    {
        var uow = Substitute.For<IUnitOfWork>();
        var user = new Usuario("Ana", "ana@teste.com", "hash");
        var command = new PutUsuarioCommand(user.Id, "Ana Silva", "novo@teste.com");
        uow.Usuario.GetById(user.Id).Returns(user);
        var result = await new PutUsuarioHandler(uow).Handle(command, CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        user.Email.Should().Be("novo@teste.com");
        await uow.Received(1).CompleteAsync(CancellationToken.None);
    }

    [Fact]
    public async Task NaoAtualizaQuandoOutroUsuarioPossuiEmail()
    {
        var uow = Substitute.For<IUnitOfWork>();
        var user = new Usuario("Ana", "ana@teste.com", "hash");
        var command = new PutUsuarioCommand(user.Id, "Outro nome", "ocupado@teste.com");
        uow.Usuario.GetById(user.Id).Returns(user);
        uow.Usuario.EmailEmUsoPorOutroUsuario(command.Email, user.Id, Arg.Any<CancellationToken>()).Returns(true);
        var result = await new PutUsuarioHandler(uow).Handle(command, CancellationToken.None);
        result.IsSuccess.Should().BeFalse();
        user.Email.Should().Be("ana@teste.com");
        user.NomeCompleto.Should().Be("Ana");
        await uow.DidNotReceive().CompleteAsync(Arg.Any<CancellationToken>());
    }
}
