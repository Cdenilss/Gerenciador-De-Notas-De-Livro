using GerenciadorDeLivro.Application.Models.Results;
using GerenciadorDeLivro.Core.Entities;
using MediatR;

namespace GerenciadorDeLivro.Application.Commands.UsuarioCommands;

public class PutUsuarioCommand: IRequest<ResultViewModel>
{
    public PutUsuarioCommand(Guid userId, string nome, string email)
    {
        UserId = userId;
        Nome = nome;
        Email = email;
    }

    public Guid UserId { get; }
    public string Nome { get;  }
    public string Email { get;  }

  
}