using GerenciadorDeLivro.Application.Models.ViewModel;
using GerenciadorDeLivro.Core.Repository;
using MediatR;
namespace GerenciadorDeLivro.Application.Queries.LivroQueries;
public class GetAllHandler(ILivroRepository repository) : IRequestHandler<GetAllQuery, ResultadoPaginado<LivrosItemViewModel>>
{
    public async Task<ResultadoPaginado<LivrosItemViewModel>> Handle(GetAllQuery request, CancellationToken cancellationToken)
        => (await repository.GetPagina(request.Pagina, request.Titulo, cancellationToken)).Mapear(LivrosItemViewModel.FromEntity);
}
