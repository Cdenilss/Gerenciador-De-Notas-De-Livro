using GerenciadorDeLivro.Application.Models.ViewModel.OpenLibrary;

namespace GerenciadorDeLivro.Application.Services;

public interface IOpenLibraryServices
{
    Task<List<OpenLibraryBookViewModel>> BuscarLivrosAsync(string titulo, CancellationToken cancellationToken);
}