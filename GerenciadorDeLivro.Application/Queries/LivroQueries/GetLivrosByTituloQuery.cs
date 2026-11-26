using GerenciadorDeLivro.Application.Models.ViewModel;
using GerenciadorDeLivro.Core.Repository;
using MediatR;

namespace GerenciadorDeLivro.Application.Queries.LivroQueries;

public record GetLivrosByTituloQuery(string Titulo) : IRequest<List<LivrosItemViewModel>>;

public class GetLivrosByTituloHandler(ILivroRepository repository)
    : IRequestHandler<GetLivrosByTituloQuery, List<LivrosItemViewModel>>
{
    public async Task<List<LivrosItemViewModel>> Handle(GetLivrosByTituloQuery request, CancellationToken cancellationToken)
    {
        var livros = await repository.BuscarPorTitulo(request.Titulo, cancellationToken);
        return livros.Select(LivrosItemViewModel.FromEntity).ToList();
    }
}
