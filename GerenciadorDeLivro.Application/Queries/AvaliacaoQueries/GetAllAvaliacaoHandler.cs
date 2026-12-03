using GerenciadorDeLivro.Application.Models.ViewModel.AvaliacaoViewModels;
using GerenciadorDeLivro.Core.Repository;
using MediatR;
namespace GerenciadorDeLivro.Application.Queries.AvaliacaoQueries;
public class GetAllAvaliacaoHandler(IAvaliacaoRepository repository) : IRequestHandler<GetAllAvaliacaoQuery, ResultadoPaginado<AvaliacoesViewModel>>
{
    public async Task<ResultadoPaginado<AvaliacoesViewModel>> Handle(GetAllAvaliacaoQuery request, CancellationToken cancellationToken)
        => (await repository.GetPagina(request.Pagina, cancellationToken)).Mapear(AvaliacoesViewModel.FromEntity);
}
