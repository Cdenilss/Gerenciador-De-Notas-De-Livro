using GerenciadorDeLivro.Application.Models.ViewModel.OpenLibrary;

using MediatR;

namespace GerenciadorDeLivro.Application.Queries.LivroQueries;

public class GetBooksOpenLibraryQuery : IRequest<List<OpenLibraryBookViewModel>>
{
    public GetBooksOpenLibraryQuery(string title)
    {
        Title = title;
    }

    public string Title { get; set; }
    
}