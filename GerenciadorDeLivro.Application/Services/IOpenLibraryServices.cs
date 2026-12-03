using GerenciadorDeLivro.Application.Models.ViewModel.OpenLibrary;

namespace GerenciadorDeLivro.Application.Services;

public interface IOpenLibraryServices
{
    Task<GerenciadorDeLivro.Core.Repository.ResultadoPaginado<OpenLibraryBookViewModel>> BuscarLivrosAsync(string titulo, int pagina, CancellationToken cancellationToken);
}