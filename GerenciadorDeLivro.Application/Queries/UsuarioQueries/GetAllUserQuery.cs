using GerenciadorDeLivro.Application.Models.ViewModel.User;
using GerenciadorDeLivro.Core.Repository;
using MediatR;
namespace GerenciadorDeLivro.Application.Queries.UsuarioQueries;
public record GetAllUserQuery(int Pagina = 1) : IRequest<ResultadoPaginado<UsuarioViewModel>>;
