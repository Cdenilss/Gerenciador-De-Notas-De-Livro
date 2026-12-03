namespace GerenciadorDeLivro.Core.Repository;

public record ResultadoPaginado<T>(IReadOnlyList<T> Itens, int Pagina, int TotalItens)
{
    public const int TamanhoPagina = 10;
    public int TamanhoDaPagina => TamanhoPagina;
    public int TotalPaginas => (int)Math.Ceiling(TotalItens / (double)TamanhoPagina);

    public ResultadoPaginado<TResult> Mapear<TResult>(Func<T, TResult> mapear)
        => new(Itens.Select(mapear).ToList(), Pagina, TotalItens);
}
