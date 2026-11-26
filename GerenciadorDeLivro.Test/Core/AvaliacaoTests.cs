using GerenciadorDeLivro.Core.Entities;

namespace GerenciadorDeLivro.Test.Core;

public class AvaliacaoTests
{
    private static Avaliacao Criar(decimal nota, DateTime inicio, DateTime fim) =>
        new(nota, null, Guid.NewGuid(), Guid.NewGuid(), inicio, fim);

    [Theory]
    [InlineData(1)]
    [InlineData(4.7)]
    [InlineData(5)]
    public void AceitaNotasNoIntervalo(decimal nota)
    {
        Assert.Equal(nota, Criar(nota, DateTime.Today, DateTime.Today).Nota);
    }

    [Theory]
    [InlineData(0.99)]
    [InlineData(5.01)]
    public void RejeitaNotasForaDoIntervalo(decimal nota)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Criar(nota, DateTime.Today, DateTime.Today));
    }

    [Fact]
    public void RejeitaTerminoAnteriorAoInicio()
    {
        Assert.Throws<ArgumentException>(() => Criar(4, DateTime.Today, DateTime.Today.AddDays(-1)));
    }

    [Fact]
    public void RejeitaTerminoFuturo()
    {
        Assert.Throws<ArgumentException>(() => Criar(4, DateTime.Today, DateTime.Today.AddDays(1)));
    }

    [Fact]
    public void AceitaTerminoHojeMesmoComHorario()
    {
        var hoje = DateTime.Today;
        var avaliacao = Criar(4, hoje.AddHours(18), hoje.AddHours(10));
        Assert.Equal(hoje, avaliacao.DataFimLeitura.Date);
    }
}
