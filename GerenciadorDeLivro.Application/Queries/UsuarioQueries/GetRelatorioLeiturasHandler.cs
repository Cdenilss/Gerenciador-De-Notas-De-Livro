using GerenciadorDeLivro.Application.Models.Reports;
using GerenciadorDeLivro.Application.Models.Results;
using GerenciadorDeLivro.Application.Services;
using GerenciadorDeLivro.Core.Repository;
using MediatR;

namespace GerenciadorDeLivro.Application.Queries.UsuarioQueries;

public class GetRelatorioLeiturasHandler(
    IAvaliacaoRepository avaliacaoRepository, IRelatorioLeiturasPdf relatorio)
    : IRequestHandler<GetRelatorioLeiturasQuery, ResultViewModel<byte[]>>
{
    public async Task<ResultViewModel<byte[]>> Handle(
        GetRelatorioLeiturasQuery request, CancellationToken cancellationToken)
    {
        var anoAtual = DateTime.Today.Year;
        if (request.Ano < 1 || request.Ano > anoAtual)
            return ResultViewModel<byte[]>.Error($"O ano deve estar entre 1 e {anoAtual}.");

        var inicio = new DateTime(request.Ano, 1, 1);
        var avaliacoes = await avaliacaoRepository.BuscarPorPeriodoDeConclusao(
            request.UsuarioId, inicio, inicio.AddYears(1), cancellationToken);

        var leituras = avaliacoes.DistinctBy(a => a.IdLivro)
            .Select(a => new LeituraRelatorioItem(
                a.Livro.Titulo, a.Livro.Autor, a.DataInicioLeitura, a.DataFimLeitura, a.Nota))
            .ToList();

        cancellationToken.ThrowIfCancellationRequested();
        return ResultViewModel<byte[]>.Success(relatorio.Gerar(request.Ano, leituras));
    }
}
