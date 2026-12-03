namespace GerenciadorDeLivro.Application.Models.Reports;

public sealed record LeituraRelatorioItem(
    string Titulo, string Autor, DateTime Inicio, DateTime Conclusao, decimal Nota);
