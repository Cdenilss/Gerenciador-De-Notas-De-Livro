using GerenciadorDeLivro.Core.Repository;
using GerenciadorDeLivro.Application.Models.ViewModel.OpenLibrary;
using GerenciadorDeLivro.Application.Services;
using MediatR;

namespace GerenciadorDeLivro.Application.Queries.LivroQueries;

public class GetBooksOpenLibraryHandler : IRequestHandler<GetBooksOpenLibraryQuery, ResultadoPaginado<OpenLibraryBookViewModel>>
{
    private readonly IOpenLibraryServices  _openLibraryServices;

    public GetBooksOpenLibraryHandler(IOpenLibraryServices openLibraryServices)
    {
        _openLibraryServices = openLibraryServices;
    }

    public async Task<ResultadoPaginado<OpenLibraryBookViewModel>> Handle(GetBooksOpenLibraryQuery request, CancellationToken cancellationToken)
    {
        return await _openLibraryServices.BuscarLivrosAsync(request.Title, request.Pagina, cancellationToken);
        
    }
}