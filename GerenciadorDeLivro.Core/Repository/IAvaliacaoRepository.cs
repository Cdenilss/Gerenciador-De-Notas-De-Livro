using GerenciadorDeLivro.Core.Entities;

namespace GerenciadorDeLivro.Core.Repository;

public interface IAvaliacaoRepository
{
    Task<ResultadoPaginado<Avaliacao>> GetPagina(int pagina, CancellationToken cancellationToken);
    Task<Avaliacao?> GetById(Guid id);
    Task <Avaliacao?> GetDetailsById(Guid id);
    Task<bool> ExistsAvaliacaoByUserId(Guid userId, Guid livroId); 
    Task<List<Avaliacao>> BuscarPorPeriodoDeConclusao(
        Guid usuarioId, DateTime inicio, DateTime fimExclusivo, CancellationToken cancellationToken);
}
