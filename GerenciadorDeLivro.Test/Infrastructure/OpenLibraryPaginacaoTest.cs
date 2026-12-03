using System.Net;
using System.Text;
using FluentAssertions;
using GerenciadorDeLivro.Infrastructure.Integrations.OpenLibrary;

namespace GerenciadorDeLivro.Test.Infrastructure;

public class OpenLibraryPaginacaoTest
{
    [Fact]
    public async Task EncaminhaPaginaELimiteERetornaMetadados()
    {
        var handler = new RespostaOpenLibrary();
        var service = new OpenLibraryServices(new HttpClient(handler) { BaseAddress = new Uri("https://openlibrary.org/") });

        var resultado = await service.BuscarLivrosAsync("O Senhor", 2, CancellationToken.None);

        handler.Uri!.Query.Should().Contain("title=O%20Senhor").And.Contain("limit=10").And.Contain("page=2");
        resultado.Pagina.Should().Be(2);
        resultado.TotalItens.Should().Be(21);
        resultado.TotalPaginas.Should().Be(3);
        resultado.TamanhoDaPagina.Should().Be(10);
        resultado.Itens.Should().ContainSingle().Which.Titulo.Should().Be("Livro");
    }

    private sealed class RespostaOpenLibrary : HttpMessageHandler
    {
        public Uri? Uri { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Uri = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"numFound\":21,\"docs\":[{\"title\":\"Livro\"}]}", Encoding.UTF8, "application/json")
            });
        }
    }
}
