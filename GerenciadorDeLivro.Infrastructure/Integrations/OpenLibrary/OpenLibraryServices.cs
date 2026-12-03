using GerenciadorDeLivro.Core.Repository;
using System.Net.Http.Json;
using GerenciadorDeLivro.Application.Models.ViewModel.OpenLibrary;
using GerenciadorDeLivro.Application.Services;
using GerenciadorDeLivro.Infrastructure.Integrations.OpenLibrary.Dtos;

namespace GerenciadorDeLivro.Infrastructure.Integrations.OpenLibrary;

public class OpenLibraryServices : IOpenLibraryServices
{
    private readonly HttpClient _httpClient;
    public OpenLibraryServices( HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ResultadoPaginado<OpenLibraryBookViewModel>> BuscarLivrosAsync(string titulo, int pagina, CancellationToken cancellationToken)
    {
        
        var tituloFormatado= Uri.EscapeDataString(titulo);
        var response = await _httpClient.GetAsync($"search.json?title={tituloFormatado}&limit=10&page={pagina}",
            cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var resultado = await response.Content
            .ReadFromJsonAsync<OpenLibrarySearchResponseDto>(
                cancellationToken: cancellationToken);
        if (resultado is null)
        {
            return new([], pagina, 0);
        }
        
        var livros = resultado.Docs
            .Select(livro => new OpenLibraryBookViewModel
            {
                Titulo = livro.Title,

                Autores = livro.AuthorName ?? [],

                AnoPrimeiraPublicacao = livro.FirstPublishYear,

                Isbn = livro.Isbn?.FirstOrDefault(),

                Editoras = livro.Publisher ?? [],

                UrlCapa = livro.CoverI.HasValue
                    ? $"https://covers.openlibrary.org/b/id/{livro.CoverI.Value}-L.jpg"
                    : null
            })
            .ToList();

        return new(livros.Take(ResultadoPaginado<OpenLibraryBookViewModel>.TamanhoPagina).ToList(), pagina, resultado.NumFound);
        
    }
}

