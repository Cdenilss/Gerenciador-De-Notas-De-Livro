using GerenciadorDeLivro.Application.Models.Results;
using MediatR;

namespace GerenciadorDeLivro.Application.Commands.UsuarioCommands;

public class ChangePasswordCommand : IRequest<ResultViewModel>
{
    public ChangePasswordCommand(string email, string code, string newPassword)
    {
        Email = email;
        Code = code;
        NewPassword = newPassword;
    }

    public string Email{get; set;}
    public string Code{get; set;}
    public string NewPassword{get;set;}
    
}