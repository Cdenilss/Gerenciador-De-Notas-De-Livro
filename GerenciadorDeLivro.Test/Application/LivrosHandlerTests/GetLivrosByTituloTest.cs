using FluentAssertions;
using GerenciadorDeLivro.Application.Queries.LivroQueries;
using GerenciadorDeLivro.Core.Entities;
using GerenciadorDeLivro.Core.Repository;
using GerenciadorDeLivro.Test.Faker;
using NSubstitute;

namespace GerenciadorDeLivro.Test.Application.LivrosHandlerTests;

public class GetLivrosByTituloTest
{
    [Fact]
    public async Task RetornaLivrosMapeadosPeloRepositorio()
    {
        var repository = Substitute.For<ILivroRepository>();
        var livro = LivroFaker.CreateLivroFaker();
        repository.GetPagina(1, "anel", Arg.Any<CancellationToken>()).Returns(new ResultadoPaginado<Livro>(new List<Livro> { livro }, 1, 1));
        var resultado = await new GetAllHandler(repository).Handle(new GetAllQuery(1, "anel"), CancellationToken.None);
        resultado.Itens.Should().ContainSingle().Which.Id.Should().Be(livro.Id);
    }
}
