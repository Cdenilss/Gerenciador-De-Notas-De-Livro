using System.Security.Claims;
using FluentAssertions;
using GerenciadorDeLivro.API.Controllers;
using GerenciadorDeLivro.Application.Models.InputModel;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace GerenciadorDeLivro.Test.Application.UsuarioHandlerTests;

public class AutorizacaoUsuarioTest
{
    [Fact]
    public async Task AdministradorNaoPodeAlterarOutroUsuario()
    {
        var mediator = Substitute.For<IMediator>();
        var controller = new UsuariosController(mediator)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        controller.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()), new Claim(ClaimTypes.Role, "Admin")], "test"));
        var result = await controller.Put(Guid.NewGuid(), new UpdateUsuarioInputModel { Nome = "Ana", Email = "a@b.com" });
        result.Should().BeOfType<ForbidResult>();
        await mediator.DidNotReceiveWithAnyArgs().Send(default!, default);
    }
}
