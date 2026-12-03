using GerenciadorDeLivro.Application.Models.Reports;

namespace GerenciadorDeLivro.Application.Services;

public interface IRelatorioLeiturasPdf
{
    byte[] Gerar(int ano, IReadOnlyList<LeituraRelatorioItem> leituras);
}
