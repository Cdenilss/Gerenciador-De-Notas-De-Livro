using GerenciadorDeLivro.Core.Repository;
using GerenciadorDeLivro.Application.Models.ViewModel.OpenLibrary;

using MediatR;

namespace GerenciadorDeLivro.Application.Queries.LivroQueries;

public class GetBooksOpenLibraryQuery : IRequest<ResultadoPaginado<OpenLibraryBookViewModel>>
{
    public GetBooksOpenLibraryQuery(string title, int pagina = 1)
    {
        Title = title;
        Pagina = pagina;
    }

    public string Title { get; set; }
    public int Pagina { get; set; }
    
}