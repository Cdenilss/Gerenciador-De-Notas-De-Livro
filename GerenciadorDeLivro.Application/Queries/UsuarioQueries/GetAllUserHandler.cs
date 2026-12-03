using GerenciadorDeLivro.Application.Models.ViewModel.User;
using GerenciadorDeLivro.Core.Repository;
using MediatR;
namespace GerenciadorDeLivro.Application.Queries.UsuarioQueries;
public class GetAllUser(IUsuarioRepository repository) : IRequestHandler<GetAllUserQuery, ResultadoPaginado<UsuarioViewModel>>
{
    public async Task<ResultadoPaginado<UsuarioViewModel>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        => (await repository.GetPagina(request.Pagina, cancellationToken)).Mapear(UsuarioViewModel.FromEntity);
}
