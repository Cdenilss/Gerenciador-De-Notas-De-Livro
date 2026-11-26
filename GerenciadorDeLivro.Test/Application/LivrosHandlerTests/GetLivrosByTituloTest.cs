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
        repository.BuscarPorTitulo("anel", Arg.Any<CancellationToken>()).Returns(new List<Livro> { livro });
        var resultado = await new GetLivrosByTituloHandler(repository).Handle(new GetLivrosByTituloQuery("anel"), CancellationToken.None);
        resultado.Should().ContainSingle().Which.Id.Should().Be(livro.Id);
    }
}
