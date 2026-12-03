using System.Globalization;
using GerenciadorDeLivro.Application.Models.Reports;
using GerenciadorDeLivro.Application.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GerenciadorDeLivro.Infrastructure.Reports;

public sealed class RelatorioLeiturasPdf : IRelatorioLeiturasPdf
{
    private const string Verde = "#243E2B";
    private const string Papel = "#FAF6EC";
    private const string Salvia = "#DCE3CE";
    private const string LinhaAlternada = "#F0EBDD";
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    private const string LivroAberto = """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 42">
          <g fill="none" stroke="#243E2B" stroke-width="2" stroke-linejoin="round">
            <path d="M32 9C24 3 15 2 5 5v28c10-3 19-2 27 4 8-6 17-7 27-4V5C49 2 40 3 32 9zm0 0v28"/>
            <path d="M10 13c6-1 12 0 17 3m-17 4c6-1 12 0 17 3m10-7c5-3 11-4 17-3m-17 10c5-3 11-4 17-3"/>
          </g>
        </svg>
        """;

    static RelatorioLeiturasPdf()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Gerar(int ano, IReadOnlyList<LeituraRelatorioItem> leituras)
    {
        return Document.Create(documento =>
        {
            documento.Page(pagina =>
            {
                pagina.Size(PageSizes.A4);
                pagina.Margin(38);
                pagina.PageColor(Papel);
                pagina.DefaultTextStyle(estilo => estilo.FontFamily("Lato").FontSize(10).FontColor(Verde));

                pagina.Content().Column(coluna =>
                {
                    coluna.Item().AlignCenter().Width(54).Svg(LivroAberto);
                    coluna.Item().PaddingTop(8).AlignCenter().Text("Relatório de Leitura").FontSize(30).Bold();
                    coluna.Item().AlignCenter().Text(ano.ToString(Cultura)).FontSize(19);

                    coluna.Item().PaddingTop(22).PaddingBottom(24).Background(Salvia)
                        .PaddingHorizontal(16).PaddingVertical(10).Row(linha =>
                        {
                            linha.RelativeItem().AlignMiddle().Text("Total de livros lidos no ano").FontSize(14).SemiBold();
                            linha.AutoItem().Background(Verde).PaddingHorizontal(14).PaddingVertical(5)
                                .Text(leituras.Count.ToString(Cultura)).FontSize(19).Bold().FontColor(Colors.White);
                        });

                    if (leituras.Count == 0)
                    {
                        coluna.Item().PaddingVertical(12).AlignCenter()
                            .Text("Nenhum livro avaliado foi concluído neste ano.");
                        return;
                    }

                    coluna.Item().Element(container => ComporTabela(container, leituras));
                });

                pagina.Footer().PaddingTop(12).BorderTop(1).BorderColor(Salvia).PaddingTop(8)
                    .AlignRight().Text(texto =>
                    {
                        texto.Span("Página ");
                        texto.CurrentPageNumber();
                        texto.Span(" de ");
                        texto.TotalPages();
                    });
            });
        }).GeneratePdf();
    }

    private static void ComporTabela(IContainer container, IReadOnlyList<LeituraRelatorioItem> leituras)
    {
        container.Table(tabela =>
        {
            tabela.ColumnsDefinition(colunas =>
            {
                colunas.RelativeColumn(3);
                colunas.RelativeColumn(2);
                colunas.ConstantColumn(73);
                colunas.ConstantColumn(73);
                colunas.ConstantColumn(42);
            });

            tabela.Header(cabecalho =>
            {
                foreach (var titulo in new[] { "Livro", "Autor", "Início", "Conclusão", "Nota" })
                    cabecalho.Cell().Background(Verde).Padding(8).Text(titulo).Bold().FontColor(Colors.White);
            });

            for (var indice = 0; indice < leituras.Count; indice++)
            {
                var leitura = leituras[indice];
                var fundo = indice % 2 == 0 ? LinhaAlternada : Papel;

                tabela.Cell().Background(fundo).Padding(8).Text(leitura.Titulo).SemiBold();
                tabela.Cell().Background(fundo).Padding(8).Text(leitura.Autor);
                tabela.Cell().Background(fundo).Padding(8).Text(leitura.Inicio.ToString("dd/MM/yyyy", Cultura));
                tabela.Cell().Background(fundo).Padding(8).Text(leitura.Conclusao.ToString("dd/MM/yyyy", Cultura));
                tabela.Cell().Background(fundo).Padding(8).Text(leitura.Nota.ToString("0.0", Cultura));
            }
        });
    }
}
